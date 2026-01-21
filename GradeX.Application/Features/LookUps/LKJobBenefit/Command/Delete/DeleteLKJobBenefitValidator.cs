
namespace GradeX.Application.Features.LKJobBenefit.Commands.Delete
{
    public class DeleteLKJobBenefitValidator : AbstractValidator<DeleteLKJobBenefitCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKJobBenefitValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKJobBenefit.IdRequired");
        }
    }
}
