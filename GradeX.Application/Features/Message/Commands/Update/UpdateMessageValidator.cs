using FluentValidation;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.Messages.Commands.Update
{
    public class UpdateMessageValidator : AbstractValidator<UpdateMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Message Id (Update لازم يكون عندك Id صحيح)
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Message Id is required.")
                .MustAsync(MessageExists).WithMessage("Message not found.");

            // Student
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentId is required.")
                .MustAsync(StudentExists).WithMessage("Student not found.");

            // Message text
            RuleFor(x => x.message)
                .NotEmpty().WithMessage("Message is required.")
                .MaximumLength(2000).WithMessage("Message is too long (max 2000 characters).");

            // XOR rule: exactly one of SchoolBranchesId or TeacherIds must be provided
            RuleFor(x => x)
                .Must(HasExactlyOneRecipientType)
                .WithMessage("You must provide either SchoolBranchesId or TeacherIds, but not both.");

            // If SchoolBranchesId is provided -> must exist
            When(x => x.SchoolBranchesId.HasValue, () =>
            {
                RuleFor(x => x.SchoolBranchesId!.Value)
                    .MustAsync(SchoolBranchExists).WithMessage("School branch not found.");
            });

            // If TeacherIds is provided -> validate list + each teacher exists
            When(x => x.TeacherIds != null && x.TeacherIds.Any(id => id != Guid.Empty), () =>
            {
                RuleFor(x => x.TeacherIds)
                    .Must(list => list.Distinct().Count() == list.Count)
                    .WithMessage("TeacherIds contains duplicates.");

                RuleForEach(x => x.TeacherIds)
                    .MustAsync(TeacherExists).WithMessage("One or more teachers not found.");
            });

            // Attachments rules
            RuleFor(x => x.Atachments)
                .NotNull().WithMessage("Attachments are required.")
                .Must(list => list.Any()).WithMessage("At least one attachment is required.")
                .Must(list => list.Count <= 5).WithMessage("Max 5 attachments are allowed.");


            RuleForEach(x => x.Atachments).ChildRules(file =>
            {
                file.RuleFor(f => f.Length)
                    .GreaterThan(0).WithMessage("Empty file is not allowed.")
                    .LessThanOrEqualTo(5 * 1024 * 1024).WithMessage("Max file size is 5MB.");

                file.RuleFor(f => f.FileName)
                    .Must(HaveAllowedExtension)
                    .WithMessage("Invalid file extension. Allowed: .jpg, .jpeg, .png, .pdf");
            });
        }

        // ✅ XOR check (UpdateMessageCommand)
        private static bool HasExactlyOneRecipientType(UpdateMessageCommand cmd)
        {
            var hasBranch = cmd.SchoolBranchesId.HasValue;

            var hasTeachers =
                cmd.TeacherIds != null &&
                cmd.TeacherIds.Any(id => id != Guid.Empty);

            return hasBranch ^ hasTeachers;
        }

        private async Task<bool> MessageExists(Guid messageId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Message>()
                .ExistsAsync(x => x.Id == messageId);
        }

        private async Task<bool> StudentExists(Guid studentId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .ExistsAsync(x => x.Id == studentId);
        }

        private async Task<bool> SchoolBranchExists(Guid branchId, CancellationToken ct)
        {
            return await _unitOfWork.Repository<SchoolBranches>()
                .ExistsAsync(x => x.Id == branchId);
        }

        private async Task<bool> TeacherExists(Guid teacherId, CancellationToken ct)
        {
            if (teacherId == Guid.Empty) return false;

            return await _unitOfWork.Repository<Teacher>()
                .ExistsAsync(x => x.Id == teacherId);
        }

        private static bool HaveAllowedExtension(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;

            var ext = System.IO.Path.GetExtension(fileName).ToLowerInvariant();
            return ext is ".jpg" or ".jpeg" or ".png" or ".pdf";
        }
    }
}
