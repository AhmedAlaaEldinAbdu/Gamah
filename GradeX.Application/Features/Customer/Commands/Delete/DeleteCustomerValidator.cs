
namespace GradeX.Application.Features.Customers.Commands.Delete
{
    public class DeleteCustomerValidator : AbstractValidator<DeleteCustomerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCustomerValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Customer.IdRequired");
        }
    }
}
