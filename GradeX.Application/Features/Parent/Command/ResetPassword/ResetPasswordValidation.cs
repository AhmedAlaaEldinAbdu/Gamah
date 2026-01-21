using FluentValidation;

namespace GradeX.Application.Features.Parent.Command.ResetPassword
{
    public class ResetPasswordValidation : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordValidation()
        {
            RuleFor(x => x.dTO.PhoneNumber)
                .NotEmpty().WithMessage("PHONE_REQUIRED")
                .Matches(@"^\+?\d{10,15}$").WithMessage("PHONE_INVALID_FORMAT");
                RuleFor(x => x.dTO.CountryCode)
                .NotEmpty().WithMessage("COUNTRY_CODE_REQUIRED")
                .Matches(@"^\+\d{1,4}$").WithMessage("COUNTRY_CODE_INVALID_FORMAT")
                .MaximumLength(5).WithMessage("COUNTRY_CODE_MAX_LENGTH_5");


            RuleFor(x => x.dTO.Otp)
                .NotEmpty().WithMessage("OTP_REQUIRED")
                .Matches(@"^\d{4}$").WithMessage("OTP_MUST_BE_4_DIGITS");

            RuleFor(x => x.dTO.Password)
                .NotEmpty().WithMessage("PASSWORD_REQUIRED")
                .MinimumLength(6).WithMessage("PASSWORD_MIN_LENGTH_6")
                .Matches(@"[A-Z]").WithMessage("PASSWORD_MUST_CONTAIN_UPPERCASE")
                .Matches(@"[a-z]").WithMessage("PASSWORD_MUST_CONTAIN_LOWERCASE")
                .Matches(@"[0-9]").WithMessage("PASSWORD_MUST_CONTAIN_NUMBER")
                .Matches(@"[\W_]").WithMessage("PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER");


            RuleFor(x => x.dTO.ConfiremPassword)
                .NotEmpty().WithMessage("CONFIRM_PASSWORD_REQUIRED")
                .Equal(x => x.dTO.Password).WithMessage("PASSWORDS_DO_NOT_MATCH");
        }
    }
}
