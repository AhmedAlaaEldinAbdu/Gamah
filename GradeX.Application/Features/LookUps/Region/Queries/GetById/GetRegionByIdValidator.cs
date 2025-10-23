

namespace GradeX.Application.Features.Regions.Queries.GetById
{
    public class GetRegionByIdValidator : AbstractValidator<GetRegionByIdQuery>
    {
        public GetRegionByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Region.IdRequired");
        }
    }
}
