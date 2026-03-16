
using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class TuitionFeesPaidServiceValidator : AbstractValidator<TuitionFeesPaidServiceDto>
    {
        public TuitionFeesPaidServiceValidator(IStringLocalizer<SharedResource> _localizer)
        {
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_AR_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_EN_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);
        }
    }
}
