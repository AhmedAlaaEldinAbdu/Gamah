
namespace GradeX.Application.Features.LKPaymentMethods.Commands.Delete
{
    public class DeleteLKPaymentMethodValidator : AbstractValidator<DeleteLKPaymentMethodCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKPaymentMethodValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKPaymentMethod.IdRequired");
        }
    }
}
