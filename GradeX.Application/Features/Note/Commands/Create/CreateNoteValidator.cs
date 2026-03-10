using FluentValidation;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.Notes.Commands.Create
{
    public class CreateNoteValidator : AbstractValidator<CreateNoteCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateNoteValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // School Branch
            RuleFor(x => x.SchoolBranchesId)
                .NotEmpty().WithMessage(_localizer["SCHOOL_BRANCH_REQUIRED"])
                .MustAsync(SchoolBranchExists).WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"]);

            // Student
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage(_localizer["StudentIdRequired"])
                .MustAsync(StudentExists).WithMessage(_localizer["StudentNotFound"]);

            // Note text
            RuleFor(x => x.note)
                .NotEmpty().WithMessage(_localizer["NOTE_REQUIRED"])
                .MaximumLength(2000).WithMessage(_localizer["NoteIsTooLong(Max2000Characters)"]);

            RuleFor(x => x.NoteType)
              .NotEqual(default(NoteType))
              .WithMessage(_localizer["NoteTypeRequired"])
              .IsInEnum()
              .WithMessage(_localizer["InvalidNoteTypeValue"]);


            // Attachments (REQUIRED)
            RuleFor(x => x.Attachments)
                .NotNull().WithMessage(_localizer["AttachmentsRequired"])
                .Must(list => list.Any()).WithMessage(_localizer["AtLeastOneAttachmentRequired"])
                .Must(list => list.Count <= 5).WithMessage(_localizer["Max5AttachmentsAreAllowed"]);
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
    }
}
