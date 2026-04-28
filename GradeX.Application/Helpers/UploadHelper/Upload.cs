
using ValidationException = GradeX.Application.Common.Response.Exceptions.ValidationException;

namespace GradeX.Infrastructure.Services
{
    public class UploadService : IUploadService
    {
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<UploadService> _localizer;

        public UploadService(
            IWebHostEnvironment hosting,
            IStringLocalizer<UploadService> localizer)
        {
            _hosting = hosting;
            _localizer = localizer;
        }

        #region Public Methods

        public async Task<string> UploadFileSmartAsync(
            IFormFile file,
            string folderName = "General")
        {
            if (file == null || file.Length == 0)
                ThrowUploadValidation(_localizer["THE_FILE_IS_EMPTY"]);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var contentType = file.ContentType;

            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var imageMimeTypes = new[] { "image/jpeg", "image/png", "image/gif" };
            var maxImageSize = 10 * 1024 * 1024;

            var documentExtensions = new[] { ".pdf", ".docx", ".xlsx", ".txt", ".doc" };
            var documentMimeTypes = new[]
            {
                "application/pdf",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "text/plain",
                "application/msword",
                "application/octet-stream"
            };
            var maxDocumentSize = 10 * 1024 * 1024;

            var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".mkv", ".webm" };
            var videoMimeTypes = new[]
            {
                "video/mp4",
                "video/x-msvideo",
                "video/quicktime",
                "video/x-matroska",
                "video/webm"
            };
            var maxVideoSize = 100 * 1024 * 1024;

            if (imageExtensions.Contains(extension) && imageMimeTypes.Contains(contentType))
            {
                if (file.Length > maxImageSize)
                    ThrowUploadValidation(_localizer["IMAGE_SIZE_EXCEEDS_THE_ALLOWED_LIMIT_OF_10MB"]);
            }
            else if (documentExtensions.Contains(extension) && documentMimeTypes.Contains(contentType))
            {
                if (file.Length > maxDocumentSize)
                    ThrowUploadValidation(_localizer["DOCUMENT_SIZE_EXCEEDS_THE_ALLOWED_LIMIT_OF_10MB"]);
            }
            else if (videoExtensions.Contains(extension) && videoMimeTypes.Contains(contentType))
            {
                if (file.Length > maxVideoSize)
                    ThrowUploadValidation(_localizer["VEDIO_SIZE_EXCEEDS_THE_ALLOWED_LIMIT_OF_100MB"]);
            }
            else
            {
                ThrowUploadValidation(_localizer["FILE_TYPE_IS_NOT_ALLOWED"]);
            }

            return await SaveFileAsync(file, folderName, extension);
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folderName)
        {
            var allowedExtensions = new HashSet<string>
            { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

            var allowedMimeTypes = new HashSet<string>
            { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension) ||
                !allowedMimeTypes.Contains(file.ContentType))
            {
                ThrowUploadValidation(
                    _localizer["ONLY_IMAGE_FILES_ARE_ALLOWED_WHEN_UPLOAD_FILE_IMAGE"]);
            }

            return await SaveFileAsync(file, folderName, extension);
        }
        public void DeleteFile(string filePath)
        {
            var fullPath = Path.Combine(_hosting.WebRootPath, filePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        #endregion

        #region Private Helpers

        private async Task<string> SaveFileAsync(IFormFile file, string folderName, string extension)
        {
            var uploadPath = Path.Combine(
                _hosting.WebRootPath,
                "Uploads",
                folderName);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var originalName = Path.GetFileNameWithoutExtension(file.FileName);
            var safeName = string.Concat(originalName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));
            if (string.IsNullOrWhiteSpace(safeName))
                safeName = Guid.NewGuid().ToString();

            var fileName = $"{safeName}{extension}";
            var fullPath = Path.Combine(uploadPath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return Path.Combine("Uploads", folderName, fileName)
                .Replace("\\", "/");
        }
        private void ThrowUploadValidation(string message)
        {
            var errorDetails = new List<details>
            {
                new details
                {
                    parameter = "UploadFile",
                    message = message
                }
            };

            throw new ValidationException(
                new Application.Common.Response.Error(
                    message: "UPLOAD_FAILED",
                    code: "VALIDATION_ERROR",
                    type: "ValidationError",
                    details: errorDetails
                )
            );
        }

        #endregion
    }
}