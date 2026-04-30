using GradeX.Application.Features.Teachers.Command.ForgetPassword.RequestForgetPassword;
using GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.RequestForgetPassword;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.UserManagement.Users.EventHandlers.ForgetPassword.ResetPassword
{
    public class ResetPasswordLandingValidation : AbstractValidator<RequestForgetPasswordLandingCommand>
    {
        public ResetPasswordLandingValidation()
        {
            RuleFor(x => x.DTO)
                .NotNull()
                .WithMessage("DTO is required.");

            When(x => x.DTO != null, () =>
            {
                RuleFor(x => x.DTO)
                    .Must(dto => HasEmail(dto) ^ HasPhone(dto)) 
                    .WithMessage("You must provide either Email or PhoneNumber (with CountryCode), but not both.");

                When(x => HasEmail(x.DTO), () =>
                {
                    RuleFor(x => x.DTO.Email)
                        .NotEmpty().WithMessage("Email is required.")
                        .EmailAddress().WithMessage("Invalid email address.");
                });

                When(x => HasPhone(x.DTO), () =>
                {
                    RuleFor(x => x.DTO.PhoneNumber)
                        .NotEmpty().WithMessage("PhoneNumber is required.")
                        .Matches(@"^\d+$").WithMessage("PhoneNumber must contain digits only.")
                        .MinimumLength(7).WithMessage("PhoneNumber is too short.")
                        .MaximumLength(15).WithMessage("PhoneNumber is too long.");

                    RuleFor(x => x.DTO.CountryCode)
                        .NotEmpty().WithMessage("CountryCode is required when PhoneNumber is provided.")
                        .Matches(@"^\+\d{1,4}$").WithMessage("Invalid CountryCode format.");
                });

                // لو حد بعت CountryCode لوحده
                When(x => !string.IsNullOrWhiteSpace(x.DTO.CountryCode) && string.IsNullOrWhiteSpace(x.DTO.PhoneNumber), () =>
                {
                    RuleFor(x => x.DTO.PhoneNumber)
                        .NotEmpty()
                        .WithMessage("PhoneNumber is required when CountryCode is provided.");
                });
            });
        }

        private static bool HasEmail(RequestForgetPasswordDto dto)
            => !string.IsNullOrWhiteSpace(dto.Email);

        private static bool HasPhone(RequestForgetPasswordDto dto)
            => !string.IsNullOrWhiteSpace(dto.PhoneNumber) || !string.IsNullOrWhiteSpace(dto.CountryCode);
    }
}
