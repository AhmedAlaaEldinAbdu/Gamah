
using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class TuitionFeesPaidServiceValidator : AbstractValidator<TuitionFeesPaidServiceDto>
    {
        public TuitionFeesPaidServiceValidator()
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");
        }
    }
}
