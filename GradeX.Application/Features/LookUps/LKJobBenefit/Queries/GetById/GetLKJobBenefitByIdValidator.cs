using GradeX.Application.Features.LKJobBenefit.Queries.GetById;

namespace GradeX.Application.Features.LKLevels.Queries.GetById
{
    public class GetLKJobBenefitByIdValidator : AbstractValidator<GetLKJobBenefitByIdQuery>
    {
        public GetLKJobBenefitByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("LKJobBenefit.IdRequired");
        }
    }
}
