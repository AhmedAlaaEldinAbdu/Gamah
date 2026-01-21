using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Parent.Command.Registration
{
    public class RegistrationParentValidation : AbstractValidator<RegistrationParentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public RegistrationParentValidation(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;



            RuleFor(x => x.UserRegisterDto)
                .NotNull().WithMessage("USER_DATA_REQUIRED");
                    RuleFor(x => x.UserRegisterDto.CountryCode)
            .NotEmpty().WithMessage("COUNTRY_CODE_REQUIRED")
            .Matches(@"^\+\d{1,4}$").WithMessage("COUNTRY_CODE_INVALID_FORMAT")
            .MaximumLength(5).WithMessage("COUNTRY_CODE_MAX_LENGTH_5");

            RuleFor(x => x.UserRegisterDto.FullName)
                .NotEmpty().WithMessage("FULL_NAME_REQUIRED")
                .MaximumLength(150).WithMessage("FULL_NAME_MAX_LENGTH_150");

            RuleFor(x => x.UserRegisterDto.Email)
                .NotEmpty().WithMessage("EMAIL_REQUIRED")
                .EmailAddress().WithMessage("EMAIL_INVALID_FORMAT")
                .MustAsync(BeUniqueEmail).WithMessage("EMAIL_ALREADY_EXISTS");

            RuleFor(x => x.UserRegisterDto.PhoneNumber)
                .NotEmpty().WithMessage("PHONE_NUMBER_REQUIRED")
    .Matches(@"^\d{8,15}$").WithMessage("PHONE_NUMBER_INVALID_FORMAT")
  .MustAsync(async (dto, phone, cancellationToken) =>
        await BeUniquePhone(phone, dto.UserRegisterDto.CountryCode, cancellationToken)).WithMessage("PHONE_NUMBER_ALREADY_EXISTS");

            RuleFor(x => x.UserRegisterDto.Password)
                .NotEmpty().WithMessage("PASSWORD_REQUIRED")
                .MinimumLength(6).WithMessage("PASSWORD_MIN_LENGTH_6")
                .Matches(@"[A-Z]").WithMessage("PASSWORD_MUST_CONTAIN_UPPERCASE")
                .Matches(@"[a-z]").WithMessage("PASSWORD_MUST_CONTAIN_LOWERCASE")
                .Matches(@"[0-9]").WithMessage("PASSWORD_MUST_CONTAIN_NUMBER")
                .Matches(@"[\W_]").WithMessage("PASSWORD_MUST_CONTAIN_SPECIAL_CHARACTER");

            RuleFor(x => x.UserRegisterDto.ConfiremPassword)
                .Equal(x => x.UserRegisterDto.Password)
                .WithMessage("PASSWORD_CONFIRMATION_MISMATCH");

            RuleFor(x => x.UserRegisterDto.LKCountryId)
                .NotEmpty().WithMessage("COUNTRY_ID_REQUIRED")
                .MustAsync(IsValidCountry).WithMessage("COUNTRY_NOT_FOUND");

            RuleFor(x => x.UserRegisterDto.RegionId)
                .MustAsync(IsValidRegion)
                .When(x => x.UserRegisterDto.RegionId.HasValue)
                .WithMessage("REGION_NOT_FOUND");

            RuleFor(x => x.UserRegisterDto.CityId)
                .MustAsync(IsValidCity)
                .When(x => x.UserRegisterDto.CityId.HasValue)
                .WithMessage("CITY_NOT_FOUND");

            RuleFor(x => x.UserRegisterDto.appLanguage)
                .NotNull().WithMessage("APP_LANGUAGE_REQUIRED")
                .IsInEnum().WithMessage("INVALID_LANGUAGE");

            RuleFor(x => x.UserRegisterDto.UserType)
                 .NotNull().WithMessage("USER_TYPE_REQUIRED")
                .IsInEnum().WithMessage("INVALID_USER_TYPE");

            RuleFor(x => x.UserRegisterDto.Latitude)
                .InclusiveBetween(-90, 90).When(x => x.UserRegisterDto.Latitude.HasValue)
                .WithMessage("INVALID_LATITUDE_RANGE");

            RuleFor(x => x.UserRegisterDto.Longitude)
                .InclusiveBetween(-180, 180).When(x => x.UserRegisterDto.Longitude.HasValue)
                .WithMessage("INVALID_LONGITUDE_RANGE");
        }

        // ✅ Check if email is unique
        private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
        {
     
            var exists = await _userManager.Users.Where(u => u.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();
            return exists == null;
        }

        // ✅ Check if phone is unique
        private async Task<bool> BeUniquePhone(string phone,string CountryCode, CancellationToken cancellationToken)
        {
            var exists = await _userManager.Users.Where(u => u.PhoneNumber == phone &&u.CountryCode==CountryCode).FirstOrDefaultAsync();
            return exists == null;
        }

        // ✅ Check if CountryId exists
        private async Task<bool> IsValidCountry(Guid id, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync();
        }

        private async Task<bool> IsValidRegion(Guid? id, CancellationToken cancellationToken)
        {
            if (id == null) return true;
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.City.Region>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync();
        }

        private async Task<bool> IsValidCity(Guid? id, CancellationToken cancellationToken)
        {
            if (id == null) return true;
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.City.City>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync();
        }
    }
}
