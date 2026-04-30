using GradeX.Application.Features.Teachers.Command.ForgetPassword.ResetPassword;
using GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.ResetPassword;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.RequestForgetPassword
{
    public class RequestForgetPasswordValidation : AbstractValidator<ResetPasswordLandingCommand>
    {
        public RequestForgetPasswordValidation()
        {

            RuleFor(x => x.dTO.Password)
                .NotEmpty().WithMessage("PASSWORD_REQUIRED")
                .MinimumLength(6).WithMessage("PASSWORD_MIN_LENGTH_6")
                .Matches(@"[A-Z]").WithMessage("PASSWORD_MUST_CONTAIN_UPPERCASE")
                .Matches(@"[a-z]").WithMessage("PASSWORD_MUST_CONTAIN_LOWERCASE")
                .Matches(@"[0-9]").WithMessage("PASSWORD_MUST_CONTAIN_NUMBER")
                .Matches(@"[\W_]").WithMessage("PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER");


            RuleFor(x => x.dTO.ConfirmPassword)
                .NotEmpty().WithMessage("CONFIRM_PASSWORD_REQUIRED")
                .Equal(x => x.dTO.Password).WithMessage("PASSWORDS_DO_NOT_MATCH");
        }
    }
}

