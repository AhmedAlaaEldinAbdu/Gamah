
namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Delete
{
    public class DeleteLKAdministrativePositionValidator : AbstractValidator<DeleteLKAdministrativePositionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKAdministrativePositionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKAdministrativePosition.IdRequired");
        }
    }
}
