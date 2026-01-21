using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.TaskStudents.Commands.Update
{
    public class UpdateTaskStudentValidator : AbstractValidator<UpdateTaskStudentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTaskStudentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Id is required
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("TASK_STUDENT_ID_REQUIRED")
                  .MustAsync(TaskStudentExists)
                .WithMessage("TASK_STUDENT_NOT_FOUND");

            // Attachment is required
            RuleFor(x => x.Attachment)
                .NotNull()
                .NotEmpty()
                .WithMessage("ATTACHMENT_REQUIRED");

            // Validate each file
            RuleForEach(x => x.Attachment)
                .Must(BeValidFileSize)
                .WithMessage("FILE_SIZE_EXCEEDED")
                .Must(BeValidFileType)
                .WithMessage("INVALID_FILE_TYPE");
        }

        private bool BeValidFileSize(IFormFile file)
        {
            if (file == null) return false;

            // Max 5 MB
            return file.Length <= 5 * 1024 * 1024;
        }

        private bool BeValidFileType(IFormFile file)
        {
            if (file == null) return false;

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png",
                ".pdf", ".doc", ".docx"
            };

            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension);
        }
        private async Task<bool> TaskStudentExists(Guid taskStudentId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<TaskStudent>()
                .ExistsAsync(x => x.Id == taskStudentId);
        }
    }
}
