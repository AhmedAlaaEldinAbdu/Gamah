
namespace GradeX.Application.Features.Customers.Commands.Update
{
    public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCustomerValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}