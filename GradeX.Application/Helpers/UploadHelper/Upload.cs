using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Error = GradeX.Application.Common.Response.Error;

namespace GradeX.Application.Helpers.UploadHelper
{
    public static class Upload
    {
        public static async Task<string> UploadFileSmartAsync(
    IFormFile file,
    Microsoft.AspNetCore.Hosting.IWebHostEnvironment hosting,
    string folderName = "General")
        {
            if (file.Length == 0)
                ThrowUploadValidation("File is empty.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var contentType = file.ContentType;

            // تحديد أنواع الملفات
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var imageMimeTypes = new[] { "image/jpeg", "image/png", "image/gif" };
            var maxImageSize = 10 * 1024 * 1024; // 10 MB

            var documentExtensions = new[] { ".pdf", ".docx", ".xlsx", ".txt" };
            var documentMimeTypes = new[]
            {
                "application/pdf",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "text/plain"
            };
            var maxDocumentSize = 10 * 1024 * 1024; // 10 MB

            var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".mkv", ".webm" };
            var videoMimeTypes = new[]
            {
                "video/mp4",
                "video/x-msvideo", // avi
                "video/quicktime", // mov
                "video/x-matroska", // mkv
                "video/webm"
            };
            var maxVideoSize = 100 * 1024 * 1024; // 200 MB

            // تحديد نوع الملف
            if (imageExtensions.Contains(extension) && imageMimeTypes.Contains(contentType))
            {
                if (file.Length > maxImageSize)
                    ThrowUploadValidation("Image size exceeds the allowed limit of 10 MB.");
            }
            else if (documentExtensions.Contains(extension) && documentMimeTypes.Contains(contentType))
            {
                if (file.Length > maxDocumentSize)
                    ThrowUploadValidation("Document size exceeds the allowed limit of 10 MB.");
            }
            else if (videoExtensions.Contains(extension) && videoMimeTypes.Contains(contentType))
            {
                if (file.Length > maxVideoSize)
                    ThrowUploadValidation("Video size exceeds the allowed limit of 100 MB.");
            }
            else
            {
                ThrowUploadValidation("File type is not allowed.");
            }

            // رفع الملف
            var uploadPath = Path.Combine(hosting.WebRootPath, "Uploads", folderName);
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return Path.Combine("Uploads", folderName, fileName).Replace("\\", "/");
        }


        private static string GetRandomName()
        {
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            List<char> characters = new List<char>()
                {'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
                'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B',
                'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P',
                'Q', 'R', 'S',  'T', 'U', 'V', 'W', 'X', 'Y', 'Z', '-', '_'};

            string Name = "";
            Random rand = new Random();
            // run the loop till I get a string of 10 characters
            for (int i = 0; i < 25; i++)
            {
                // Get random numbers, to get either a character or a number...
                int random = rand.Next(0, 3);
                if (random == 1)
                {
                    // use a number
                    random = rand.Next(0, numbers.Count);
                    Name += numbers[random].ToString();
                }
                else
                {
                    random = rand.Next(0, characters.Count);
                    Name += characters[random].ToString();
                }
            }
            return Name;
        }
        #region Private Helpers
        private static void ThrowUploadValidation(string message)
        {
            var errorDetails = new List<details>
            {
                new details
                {
                    parameter = "UploadFile",
                    message = message
                }
            };

            throw new GradeX.Application.Common.Response.Exceptions.ValidationException(
                new Error(
                    message: "UPLOAD_FAILED",
                    code: "VALIDATION_ERROR",
                    type: "ValidationError",
                    details: errorDetails
                )
            );
        }

        #endregion
        public static void DeleteFile(string filePath, IWebHostEnvironment hosting)
        {
            var fullPath = Path.Combine(hosting.WebRootPath, filePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        public static async Task<string> UploadFiles(IFormFile file, Microsoft.AspNetCore.Hosting.IWebHostEnvironment hosting, string pathName, string property)
        {
            if (!string.IsNullOrEmpty(property))
            {
                string path = Path.Combine(hosting.WebRootPath, "Uploads", property, pathName);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var filesNames = Directory.GetFiles(path);
                var isNotFinished = true;
                var newFileName = "";
                while (isNotFinished)
                {
                    newFileName = GetRandomName() + "." + file.FileName.Split(".").Last();
                    if (!filesNames.Contains(newFileName))
                    {
                        isNotFinished = false;
                    }
                }
                using (FileStream stream = new FileStream(Path.Combine(path, newFileName), FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                return "Uploads/" + property + "/" + pathName + "/" + newFileName;
            }
            else
            {
                return await UploadFiles(file, hosting, pathName);
            }
        }
        public static async Task<string> UploadFiles(IFormFile file, Microsoft.AspNetCore.Hosting.IWebHostEnvironment hosting, string pathName)
        {
            string path = Path.Combine(hosting.WebRootPath, "Uploads", pathName.ToString());
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var filesNames = Directory.GetFiles(path);
            var isNotFinished = true;
            var newFileName = "";
            while (isNotFinished)
            {
                newFileName = GetRandomName() + "." + file.FileName.Split(".").Last();
                if (!filesNames.Contains(newFileName))
                {
                    isNotFinished = false;
                }
            }
            using (FileStream stream = new FileStream(Path.Combine(path, newFileName), FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return "Uploads/" + pathName + "/" + newFileName;
        }
        public static async Task<string> UploadImage(IFormFile file, Microsoft.AspNetCore.Hosting.IWebHostEnvironment hosting, string pathName)
        {
            // Allowed image MIME types and extensions
            var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            var allowedMimeTypes = new HashSet<string> { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp" };

            // Validate file type
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension) || !allowedMimeTypes.Contains(file.ContentType))
            {
                throw new InvalidOperationException("Only image files are allowed when upload fileImage. ");
            }
            string path = Path.Combine(hosting.WebRootPath, "Uploads", pathName.ToString());
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var filesNames = Directory.GetFiles(path);
            var isNotFinished = true;
            var newFileName = "";
            while (isNotFinished)
            {
                newFileName = GetRandomName() + "." + file.FileName.Split(".").Last();
                if (!filesNames.Contains(newFileName))
                {
                    isNotFinished = false;
                }
            }
            using (FileStream stream = new FileStream(Path.Combine(path, newFileName), FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return Path.Combine("Uploads", pathName, newFileName).Replace("\\", "/");


        }
    }
}
