

namespace GradeX.Application.Features.Offers.Queries.GetById
{
    public class GetOfferByIdValidator : AbstractValidator<GetOfferByIdQuery>
    {
        public GetOfferByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Offer.IdRequired");
        }
    }
}
