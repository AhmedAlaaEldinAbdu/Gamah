

namespace GradeX.Application.Features.Customers.Commands.Create
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCustomerValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
