

namespace GradeX.Application.Features.LKLevels.Queries.GetById
{
    public class GetLKLevelByIdValidator : AbstractValidator<GetLKLevelByIdQuery>
    {
        public GetLKLevelByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("LKLevel.IdRequired");
        }
    }
}
