namespace GradeX.Application.Contracts.Services
{
    public interface IUploadService
    {
        Task<string> UploadFileSmartAsync(
            IFormFile file,
            string folderName = "General");

        Task<string> UploadImageAsync(
            IFormFile file,
            string folderName);

        void DeleteFile(string filePath);
    }
}