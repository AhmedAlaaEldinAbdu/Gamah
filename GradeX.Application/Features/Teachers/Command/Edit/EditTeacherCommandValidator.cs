using GradeX.Application.Features.Teachers.Command.Edit;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Validators
{
    public class EditTeacherCommandValidator : AbstractValidator<EditTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public EditTeacherCommandValidator(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(_localizer["FULLNAME_REQUIRED"])
                .MaximumLength(150).WithMessage(_localizer["FULLNAME_MUST_BE_LESS_THAN_150_CHARACTERS"]);

            RuleFor(x => x.Email)
            .NotEmpty().WithMessage(_localizer["EMAIL_REQUIRED"])
            .EmailAddress().WithMessage(_localizer["EMAIL_INVALID_FORMAT"])
            .MustAsync(BeUniqueEmail).WithMessage(_localizer["EMAIL_ALREADY_EXISTS"]);

            RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(_localizer["PHONE_NUMBER_REQUIRED"])
            .Matches(@"^\d{8,15}$").WithMessage(_localizer["PHONE_NUMBER_INVALID_FORMAT"])
            .MustAsync(BeUniquePhone)
            .WithMessage(_localizer["PHONE_NUMBER_ALREADY_EXISTS"]);

            #region Country validation
            RuleFor(x => x.LKCountryId)
            .NotEmpty().WithMessage(_localizer["COUNTRY_ID_REQUIRED"])
            .MustAsync(IsValidCountry).WithMessage(_localizer["COUNTRY_NOT_FOUND"]);

            RuleFor(x => x.LKCountryId)
           .MustAsync(IsSupportedCountry)
           .WithMessage(_localizer["COUNTRY_NOT_SUPPORTED"]);

            RuleFor(x => x.CountryCode)
               .NotEmpty().WithMessage(_localizer["COUNTRY_CODE_REQUIRED"])
               .Matches(@"^\+\d{1,4}$").WithMessage(_localizer["COUNTRY_CODE_INVALID_FORMAT"])
               .MaximumLength(5).WithMessage(_localizer["COUNTRY_CODE_MAX_LENGTH_5"]);

            RuleFor(x => x)
                .MustAsync(IsCountryCodeMatchCountry)
                .WithMessage(_localizer["COUNTRY_CODE_NOT_MATCH_COUNTRY"]);
            #endregion

            RuleFor(x => x.BirthDate)
                .LessThan(DateTime.Now).WithMessage(_localizer["INVALID_BIRTH_DATE_FUTURE"]);

            RuleFor(x => x.NationalityId)
                 .NotEmpty().WithMessage(_localizer["NATIONALITY_REQUIRED"])
                 .MustAsync(IsValidNationality).WithMessage(_localizer["NATIONALITY_NOT_FOUND"]);


            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());
            RuleForEach(x => x.Experience).SetValidator(new ExperienceValidator());
            RuleForEach(x => x.Courses).SetValidator(new CourseValidator());
        }
        private async Task<bool> IsValidCountry(Guid id, CancellationToken ct)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(ct);
        }
        private async Task<bool> IsSupportedCountry(Guid countryId, CancellationToken ct)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();

            var country = await repo
                .GetAllAsNoTracking(c => c.Id == countryId)
                .Select(c => c.CountryCode)
                .FirstOrDefaultAsync(ct);

            if (country == null)
                return false;

            return country == "EGY" || country == "KSA";
        }
        private async Task<bool> IsCountryCodeMatchCountry(EditTeacherCommand command, CancellationToken ct)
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
        private async Task<bool> BeUniqueEmail(EditTeacherCommand command, string email, CancellationToken ct)
        {
            var exists = await _userManager.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Id != command.UserId, ct); // استثناء نفس المستخدم
            return !exists;
        }
        private async Task<bool> BeUniquePhone(EditTeacherCommand command, string phone, CancellationToken ct)
        {
            var exists = await _userManager.Users
                .AnyAsync(u =>
                    u.PhoneNumber == phone &&
                    u.CountryCode == command.CountryCode &&
                    u.Id != command.UserId,
                    ct);

            return !exists;
        }
        private async Task<bool> IsValidNationality(Guid id, CancellationToken ct)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(ct);
        }
    }

    public class QualificationValidator : AbstractValidator<EditTeacherLkQualificationDto>
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        public QualificationValidator()
        {
            RuleFor(x => x.LKQualificationId).NotEmpty();
            RuleFor(x => x.GraduationYear)
                .InclusiveBetween(1900, DateTime.Now.Year).WithMessage(_localizer["INVALID_GRADUATION_YEAR"]);
        }
    }

    public class ExperienceValidator : AbstractValidator<EditTeacherExperienceDto>
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        public ExperienceValidator()
        {
            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage(_localizer["START_DATE_CANNOT_BE_IN_THE_FUTURE"]);

            // EndDate لازم موجود لو IsPresent == false
            RuleFor(x => x)
                .Must(x => x.IsPresent || x.EndDate.HasValue)
                .WithMessage(_localizer["END_DATE_IS_REQUIRED_IF_EXPERIENCE_IS_NOT_CURRENT"]);

            RuleFor(x => x.EndDate)
                .Must((exp, endDate) => !endDate.HasValue || endDate.Value >= exp.StartDate)
                .WithMessage(_localizer["END_DATE_CANNOT_BE_BEFORE_START_DATE"]);

            RuleFor(x => x.EndDate)
                .Must(endDate => !endDate.HasValue || endDate.Value <= DateTime.UtcNow)
                .WithMessage(_localizer["END_DATE_CANNOT_BE_IN_THE_FUTURE"]);

        }

    }
    public class CourseValidator : AbstractValidator<EditTeacherCourseDto>
    {
        private readonly IStringLocalizer<SharedResource> _localizer;
        public CourseValidator()
        {
            RuleFor(x => x.StartDate).LessThanOrEqualTo(DateTime.Now);
            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage(_localizer["END_DATE_MUST_BE_AFTER_DATE"]);
        }
    }
}