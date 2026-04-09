

namespace GradeX.Application.Features.Customers.Queries.GetById
{
    public class GetCustomerByIdValidator : AbstractValidator<GetCustomerByIdQuery>
    {
        public GetCustomerByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Customer.IdRequired");
        }
    }
}
