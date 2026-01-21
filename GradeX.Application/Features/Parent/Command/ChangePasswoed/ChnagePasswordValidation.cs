using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Parent.Command.ChangePasswoed
{
    public class ChnagePasswordValidation :AbstractValidator<ChangePasswordCommand>
    {
        public ChnagePasswordValidation()
        {
            RuleFor(x => x.DTO.OldPassword)
                .NotEmpty().WithMessage("PHONE_REQUIRED");

         

            RuleFor(x => x.DTO.NewPassword)
                .NotEmpty().WithMessage("PASSWORD_REQUIRED")
                .MinimumLength(6).WithMessage("PASSWORD_MIN_LENGTH_6")
                .Matches(@"[A-Z]").WithMessage("PASSWORD_MUST_CONTAIN_UPPERCASE")
                .Matches(@"[a-z]").WithMessage("PASSWORD_MUST_CONTAIN_LOWERCASE")
                .Matches(@"[0-9]").WithMessage("PASSWORD_MUST_CONTAIN_NUMBER")
                .Matches(@"[\W_]").WithMessage("PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER");


            RuleFor(x => x.DTO.ConfiremPassword)
                .NotEmpty().WithMessage("CONFIRM_PASSWORD_REQUIRED")
                .Equal(x => x.DTO.NewPassword).WithMessage("PASSWORDS_DO_NOT_MATCH");
        }
    }
}

