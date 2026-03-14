namespace GradeX.Application.Features.Parent.Command.ChangePasswoed
{
    public class ChnagePasswordValidation : AbstractValidator<ChangePasswordCommand>
    {
        public ChnagePasswordValidation(IStringLocalizer<SharedResource> _localizer)
        {
            RuleFor(x => x.DTO.OldPassword)
                .NotEmpty().WithMessage(_localizer["PHONE_REQUIRED"]);



            RuleFor(x => x.DTO.NewPassword)
                .NotEmpty().WithMessage(_localizer["PASSWORD_REQUIRED"])
                .MinimumLength(6).WithMessage(_localizer["PASSWORD_MIN_LENGTH_6"])
                .Matches(@"[A-Z]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_UPPERCASE"])
                .Matches(@"[a-z]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_LOWERCASE"])
                .Matches(@"[0-9]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_NUMBER"])
                .Matches(@"[\W_]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER"]);


            RuleFor(x => x.DTO.ConfiremPassword)
                .NotEmpty().WithMessage(_localizer["CONFIRM_PASSWORD_REQUIRED"])
                .Equal(x => x.DTO.NewPassword).WithMessage(_localizer["PASSWORDS_DO_NOT_MATCH"]);
        }
    }
}

