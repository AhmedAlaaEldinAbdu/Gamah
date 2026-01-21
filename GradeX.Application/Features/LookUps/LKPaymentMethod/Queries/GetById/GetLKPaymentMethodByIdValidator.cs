

namespace GradeX.Application.Features.LKPaymentMethods.Queries.GetById
{
    public class GetLKPaymentMethodByIdValidator : AbstractValidator<GetLKPaymentMethodByIdQuery>
    {
        public GetLKPaymentMethodByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("LKPaymentMethod.IdRequired");
        }
    }
}
