using FluentValidation;
using GradeX.Application.Features.Teachers.Command.ForgetPassword.VerifyForgetPassword;
using GradeX.Application.Helpers.Dto;

namespace GradeX.Application.Features.Teachers.Command.ForgetPassword.VerifyForgetPassword
{
    public class VerifyForgetPasswordValidation : AbstractValidator<VerifyForgetPasswordCommand>
    {
        public VerifyForgetPasswordValidation()
        {
            RuleFor(x => x.DTO)
                .NotNull()
                .WithMessage("DTO is required.");

            When(x => x.DTO != null, () =>
            {
                // OTP Required
                RuleFor(x => x.DTO.Otp)
                    .NotEmpty().WithMessage("OTP is required.")
                     .Matches(@"^\d{4}$").WithMessage("OTP_MUST_BE_4_DIGITS");

                // Must provide exactly one identifier: Email OR (PhoneNumber + CountryCode)
                RuleFor(x => x.DTO)
                    .Must(dto => HasEmail(dto) ^ HasPhone(dto)) // XOR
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
                        .Matches(@"^\+?\d{1,4}$").WithMessage("Invalid CountryCode format.");
                });

                // if CountryCode is provided alone
                When(x => !string.IsNullOrWhiteSpace(x.DTO.CountryCode) && string.IsNullOrWhiteSpace(x.DTO.PhoneNumber), () =>
                {
                    RuleFor(x => x.DTO.PhoneNumber)
                        .NotEmpty()
                        .WithMessage("PhoneNumber is required when CountryCode is provided.");
                });

                // if PhoneNumber is provided alone
                When(x => !string.IsNullOrWhiteSpace(x.DTO.PhoneNumber) && string.IsNullOrWhiteSpace(x.DTO.CountryCode), () =>
                {
                    RuleFor(x => x.DTO.CountryCode)
                        .NotEmpty()
                        .WithMessage("CountryCode is required when PhoneNumber is provided.");
                });
            });
        }

        private static bool HasEmail(VerifyForgetPasswordDto dto)
            => !string.IsNullOrWhiteSpace(dto.Email);

        private static bool HasPhone(VerifyForgetPasswordDto dto)
            => !string.IsNullOrWhiteSpace(dto.PhoneNumber) || !string.IsNullOrWhiteSpace(dto.CountryCode);
    }
}
