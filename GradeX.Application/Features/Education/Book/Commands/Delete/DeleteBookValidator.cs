
namespace GradeX.Application.Features.Books.Commands.Delete
{
    public class DeleteBookValidator : AbstractValidator<DeleteBookCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBookValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Book.IdRequired");
        }
    }
}
