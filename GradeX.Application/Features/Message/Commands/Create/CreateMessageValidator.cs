namespace GradeX.Application.Features.Messages.Commands.Create
{
    public class CreateMessageValidator : AbstractValidator<CreateMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // Basic fields
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentIdRequired")
                .MustAsync(StudentExists).WithMessage("StudentNotFound");

            RuleFor(x => x.message)
                .NotEmpty().WithMessage("MessageRequired")
                .MaximumLength(2000).WithMessage("MessageIsTooLong(Max2000Characters)");

            // XOR rule: exactly one of SchoolBranchesId or TeacherIds must be provided
            RuleFor(x => x)
                .Must(HasExactlyOneRecipientType)
                .WithMessage("YOU_MUST_PTOVIDE_EITHER_SCOOL_BRANCH_ID_OR_TEACHER_IDs_BUT_NOT_BOTH");

            // If SchoolBranchesId is provided -> must exist
            When(x => x.SchoolBranchesId.HasValue, () =>
            {
                RuleFor(x => x.SchoolBranchesId!.Value)
                    .MustAsync(SchoolBranchExists).WithMessage("SCHOOL_BRANCH_NOT_FOUND");
            });

            // If TeacherIds is provided -> validate list + each teacher exists
            When(x => x.TeacherIds != null && x.TeacherIds.Any(), () =>
            {
                RuleFor(x => x.TeacherIds)
                    .Must(list => list.Distinct().Count() == list.Count)
                    .WithMessage("TeacherIdsContainsDuplicates");

                RuleForEach(x => x.TeacherIds)
                    .MustAsync(TeacherExists).WithMessage("TEACHER_NOT_FOUND");
            });

            // (Optional) Attachments rules
            RuleFor(x => x.Atachments)
          .NotNull().WithMessage("AttachmentsRequired")
          .Must(list => list.Any()).WithMessage("AtLeastOneAttachmentRequired")
          .Must(list => list.Count <= 5).WithMessage("Max5AttachmentsAreAllowed");
        }

        // ✅ XOR check
        private static bool HasExactlyOneRecipientType(CreateMessageCommand cmd)
        {
            var hasBranch = cmd.SchoolBranchesId.HasValue;

            var hasTeachers =
                cmd.TeacherIds != null &&
                cmd.TeacherIds.Any(id => id != Guid.Empty);

            // Exactly one must be true
            return hasBranch ^ hasTeachers;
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
    }
}
