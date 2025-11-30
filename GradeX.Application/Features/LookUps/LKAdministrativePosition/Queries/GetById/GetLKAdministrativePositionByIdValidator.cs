

namespace GradeX.Application.Features.LKAdministrativePositions.Queries.GetById
{
    public class GetLKAdministrativePositionByIdValidator : AbstractValidator<GetLKAdministrativePositionByIdQuery>
    {
        public GetLKAdministrativePositionByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("LKAdministrativePosition.IdRequired");
        }
    }
}
