using FluentValidation;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.Notes.Commands.Update
{
    public class UpdateNoteValidator : AbstractValidator<UpdateNoteCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateNoteValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Note Id
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Note Id is required.")
                .MustAsync(NoteExists).WithMessage("Note not found.");

            // School Branch
            RuleFor(x => x.SchoolBranchesId)
                .NotEmpty().WithMessage("SchoolBranchesId is required.")
                .MustAsync(SchoolBranchExists).WithMessage("School branch not found.");

            // Student
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentId is required.")
                .MustAsync(StudentExists).WithMessage("Student not found.");

            // Note text
            RuleFor(x => x.note)
                .NotEmpty().WithMessage("Note is required.")
                .MaximumLength(2000).WithMessage("Note is too long (max 2000 characters).");

            // NoteType (Required + valid enum)
            RuleFor(x => x.NoteType)
                .NotEqual(default(NoteType)).WithMessage("NoteType is required.")
                .IsInEnum().WithMessage("Invalid NoteType value.");

            // Attachments (REQUIRED)
            RuleFor(x => x.Attachments)
                .NotNull().WithMessage("Attachments are required.")
                .Must(list => list.Any()).WithMessage("At least one attachment is required.")
                .Must(list => list.Count <= 5).WithMessage("Max 5 attachments are allowed.");

            RuleForEach(x => x.Attachments).ChildRules(file =>
            {
                file.RuleFor(f => f.Length)
                    .GreaterThan(0).WithMessage("Empty file is not allowed.")
                    .LessThanOrEqualTo(5 * 1024 * 1024).WithMessage("Max file size is 5MB.");

                file.RuleFor(f => f.FileName)
                    .Must(HaveAllowedExtension)
                    .WithMessage("Invalid file extension. Allowed: .jpg, .jpeg, .png, .pdf");
            });
        }

        private async Task<bool> NoteExists(Guid noteId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Note>()
                .ExistsAsync(x => x.Id == noteId);
        }

        private async Task<bool> SchoolBranchExists(Guid branchId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<SchoolBranches>()
                .ExistsAsync(x => x.Id == branchId);
        }

        private async Task<bool> StudentExists(Guid studentId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .ExistsAsync(x => x.Id == studentId);
        }

        private static bool HaveAllowedExtension(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;

            var ext = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
            return ext is ".jpg" or ".jpeg" or ".png" or ".pdf";
        }
    }
}
