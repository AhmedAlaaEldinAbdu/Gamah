

namespace GradeX.Application.Features.Citys.Queries.GetById
{
    public class GetCityByIdValidator : AbstractValidator<GetCityByIdQuery>
    {
        public GetCityByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("City.IdRequired");
        }
    }
}
