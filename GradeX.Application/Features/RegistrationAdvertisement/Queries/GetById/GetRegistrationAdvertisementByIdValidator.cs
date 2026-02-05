

namespace GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById
{
    public class GetRegistrationAdvertisementByIdValidator : AbstractValidator<GetRegistrationAdvertisementByIdQuery>
    {
        public GetRegistrationAdvertisementByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("RegistrationAdvertisement.IdRequired");
        }
    }
}
