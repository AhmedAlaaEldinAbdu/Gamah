
namespace GradeX.Application.Features.Notes.Commands.Delete
{
    public class DeleteNoteValidator : AbstractValidator<DeleteNoteCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteNoteValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Note.IdRequired");
        }
    }
}
