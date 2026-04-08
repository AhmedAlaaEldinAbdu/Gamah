
namespace GradeX.Application.Features.TeacherNotes.Commands.Delete
{
    public class DeleteTeacherNoteValidator : AbstractValidator<DeleteTeacherNoteCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeacherNoteValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("TeacherNote.IdRequired");
        }
    }
}
