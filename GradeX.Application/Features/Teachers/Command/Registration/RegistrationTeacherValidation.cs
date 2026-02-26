using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
namespace GradeX.Application.Features.Teachers.Command.Registration
{

    public class RegistrationTeacherValidation : AbstractValidator<RegistrationTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public RegistrationTeacherValidation(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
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

            RuleFor(x => x)
            .MustAsync(IsCountryCodeMatchCountry)
            .WithMessage(_localizer["COUNTRY_CODE_NOT_MATCH_COUNTRY"]);


            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage(_localizer["PHONE_NUMBER_REQUIRED"])
                .Matches(@"^\d{8,15}$").WithMessage(_localizer["PHONE_NUMBER_INVALID_FORMAT"])
                .MustAsync(async (command, phone, ct) =>
                    await BeUniquePhone(phone, command.CountryCode, ct))
                .WithMessage(_localizer["PHONE_NUMBER_ALREADY_EXISTS"]);
            RuleFor(x => x.MaterialId)
    .NotNull().WithMessage(_localizer["MATERIAL_REQUIRED"])
    .Must(x => x.Any()).WithMessage(_localizer["MATERIAL_REQUIRED"])
    .MustAsync(AreValidMaterials).WithMessage(_localizer["INVALID_MATERIAL"]);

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

            RuleFor(x => x.NationalityId)
                .NotEmpty().WithMessage(_localizer["NATIONALITY_REQUIRED"])
                .MustAsync(IsValidNationality).WithMessage(_localizer["NATIONALITY_NOT_FOUND"]);

            RuleFor(x => x.appLanguage)
                .NotNull().WithMessage(_localizer["APP_LANGUAGE_REQUIRED"])
                .IsInEnum().WithMessage(_localizer["INVALID_LANGUAGE"]);

            RuleFor(x => x.UserType)
                .NotNull().WithMessage(_localizer["USER_TYPE_REQUIRED"])
                .IsInEnum().WithMessage(_localizer["INVALID_USER_TYPE"]);

            RuleFor(x => x.Job)
                .NotNull().WithMessage(_localizer["JOB_TYPE_REQUIRED"])
                .IsInEnum().WithMessage(_localizer["INVALID_JOB_TYPE"]);

            RuleFor(x => x.BirthDate)
                .NotEmpty().WithMessage(_localizer["BIRTH_DATE_REQUIRED"])
                .LessThan(DateTime.Now).WithMessage(_localizer["INVALID_BIRTH_DATE_FUTURE"]);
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
        private async Task<bool> AreValidMaterials(
List<Guid> materialIds,
CancellationToken ct)
        {
            if (materialIds == null || !materialIds.Any())
                return false;

            var repo = _unitOfWork.Repository<Domain.Entities.Education.Material>();

            var count = await repo.GetAllAsNoTracking(m =>
                    materialIds.Contains(m.Id))
                .CountAsync(ct);

            // لازم كل الـ Ids تكون موجودة
            return count == materialIds.Distinct().Count();
        }

        private async Task<bool> IsValidCountry(Guid id, CancellationToken ct)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(ct);
        }

        private async Task<bool> IsValidNationality(Guid id, CancellationToken ct)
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