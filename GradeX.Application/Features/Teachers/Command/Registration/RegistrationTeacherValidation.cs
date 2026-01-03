using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;
namespace GradeX.Application.Features.Teachers.Command.Registration
{

    public class RegistrationTeacherValidation : AbstractValidator<RegistrationTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public RegistrationTeacherValidation(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("FULL_NAME_REQUIRED")
                .MaximumLength(150).WithMessage("FULL_NAME_MAX_LENGTH_150");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("EMAIL_REQUIRED")
                .EmailAddress().WithMessage("EMAIL_INVALID_FORMAT")
                .MustAsync(BeUniqueEmail).WithMessage("EMAIL_ALREADY_EXISTS");

            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("COUNTRY_CODE_REQUIRED")
                .Matches(@"^\+\d{1,4}$").WithMessage("COUNTRY_CODE_INVALID_FORMAT")
                .MaximumLength(5).WithMessage("COUNTRY_CODE_MAX_LENGTH_5");

            RuleFor(x => x)
            .MustAsync(IsCountryCodeMatchCountry)
            .WithMessage("COUNTRY_CODE_NOT_MATCH_COUNTRY");


            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("PHONE_NUMBER_REQUIRED")
                .Matches(@"^\d{8,15}$").WithMessage("PHONE_NUMBER_INVALID_FORMAT")
                .MustAsync(async (command, phone, ct) =>
                    await BeUniquePhone(phone, command.CountryCode, ct))
                .WithMessage("PHONE_NUMBER_ALREADY_EXISTS");
            RuleFor(x => x.MaterialId)
    .NotNull().WithMessage("MATERIAL_REQUIRED")
    .Must(x => x.Any()).WithMessage("MATERIAL_REQUIRED")
    .MustAsync(AreValidMaterials).WithMessage("INVALID_MATERIAL");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("PASSWORD_REQUIRED")
                .MinimumLength(6).WithMessage("PASSWORD_MIN_LENGTH_6")
                .Matches(@"[A-Z]").WithMessage("PASSWORD_MUST_CONTAIN_UPPERCASE")
                .Matches(@"[a-z]").WithMessage("PASSWORD_MUST_CONTAIN_LOWERCASE")
                .Matches(@"[0-9]").WithMessage("PASSWORD_MUST_CONTAIN_NUMBER")
                .Matches(@"[\W_]").WithMessage("PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER");

            RuleFor(x => x.ConfiremPassword)
                .Equal(x => x.Password)
                .WithMessage("PASSWORD_CONFIRMATION_MISMATCH");

            RuleFor(x => x.LKCountryId)
                .NotEmpty().WithMessage("COUNTRY_ID_REQUIRED")
                .MustAsync(IsValidCountry).WithMessage("COUNTRY_NOT_FOUND");

            RuleFor(x => x.NationalityId)
                .NotEmpty().WithMessage("NATIONALITY_REQUIRED")
                .MustAsync(IsValidNationality).WithMessage("NATIONALITY_NOT_FOUND");

            RuleFor(x => x.appLanguage)
                .NotNull().WithMessage("APP_LANGUAGE_REQUIRED")
                .IsInEnum().WithMessage("INVALID_LANGUAGE");

            RuleFor(x => x.UserType)
                .NotNull().WithMessage("USER_TYPE_REQUIRED")
                .IsInEnum().WithMessage("INVALID_USER_TYPE");

            RuleFor(x => x.Job)
                .NotNull().WithMessage("JOB_TYPE_REQUIRED")
                .IsInEnum().WithMessage("INVALID_JOB_TYPE");

            RuleFor(x => x.BirthDate)
                .NotEmpty().WithMessage("BIRTH_DATE_REQUIRED")
                .LessThan(DateTime.Now).WithMessage("INVALID_BIRTH_DATE_FUTURE");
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