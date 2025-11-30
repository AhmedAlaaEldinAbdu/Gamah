
namespace GradeX.Application.Features.LKLevels.Commands.Delete
{
    public class DeleteLKLevelsValidator : AbstractValidator<DeleteLKLevelsCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKLevelsValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKLevel.IdRequired");
        }
    }
}
