using FluentValidation;
using GradeX.Application.Features.Teachers.Command.Registration;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.UserManagement.Users.Commands.CreateSchoolOwner
{
    public class CreateSchoolOwnerValidation
        : AbstractValidator<CreateSchoolOwnerCommand>
    {


        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public CreateSchoolOwnerValidation(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(_localizer[_localizer["FULL_NAME_REQUIRED"]])
                .MaximumLength(150).WithMessage(_localizer["FULL_NAME_MAX_LENGTH_150"]);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_localizer["EMAIL_REQUIRED"])
                .EmailAddress().WithMessage(_localizer["EMAIL_INVALID_FORMAT"])
                .MustAsync(BeUniqueEmail).WithMessage(_localizer["EMAIL_ALREADY_EXISTS"]);

            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage(_localizer["COUNTRY_CODE_REQUIRED"])
                .Matches(@"^\+\d{1,4}$").WithMessage(_localizer["COUNTRY_CODE_INVALID_FORMAT"])
                .MaximumLength(5).WithMessage(_localizer["COUNTRY_CODE_MAX_LENGTH_5"]);

     

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage(_localizer["PHONE_NUMBER_REQUIRED"])
                .Matches(@"^\d{8,15}$").WithMessage(_localizer["PHONE_NUMBER_INVALID_FORMAT"])
                .MustAsync(async (command, phone, ct) =>
                    await BeUniquePhone(phone, command.CountryCode, ct))
                .WithMessage(_localizer["PHONE_NUMBER_ALREADY_EXISTS"]);


            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(_localizer["PASSWORD_REQUIRED"])
                .MinimumLength(6).WithMessage(_localizer["PASSWORD_MIN_LENGTH_6"])
                .Matches(@"[A-Z]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_UPPERCASE"])
                .Matches(@"[a-z]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_LOWERCASE"])
                .Matches(@"[0-9]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_NUMBER"])
                .Matches(@"[\W_]").WithMessage(_localizer["PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER"]);

            RuleFor(x => x.ConfiremPassword)
                .Equal(x => x.Password)
                .WithMessage(_localizer["PASSWORD_CONFIRMATION_MISMATCH"]);

            RuleFor(x => x.LKCountryId)
                .NotEmpty().WithMessage(_localizer["COUNTRY_ID_REQUIRED"])
                .MustAsync(IsValidCountry).WithMessage(_localizer["COUNTRY_NOT_FOUND"]);

        }

        // ---------------------------------------------
        // Validation Helpers
        // ---------------------------------------------

        private async Task<bool> BeUniqueEmail(string email, CancellationToken ct)
        {
            var exists = await _userManager.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower(), ct);
            return !exists;
        }

        private async Task<bool> BeUniquePhone(string phone, string countryCode, CancellationToken ct)
        {
            var exists = await _userManager.Users
                .AnyAsync(u => u.PhoneNumber == phone && u.CountryCode == countryCode, ct);
            return !exists;
        }
   

        private async Task<bool> IsValidCountry(Guid id, CancellationToken ct)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(ct);
        }

   
        private async Task<bool> IsCountryCodeMatchCountry(
    RegistrationTeacherCommand command,
    CancellationToken ct)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();

            var country = await repo
                .GetAllAsNoTracking(c => c.Id == command.LKCountryId)
                .Select(c => new { c.AreaCode })
                .FirstOrDefaultAsync(ct);

            if (country == null)
                return false;

            return country.AreaCode == command.CountryCode;
        }
    }
}