using GradeX.Application.Features.Teachers.Command.Edit;
using GradeX.Domain.Entities.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.Teachers.Validators
{
    public class EditTeacherCommandValidator : AbstractValidator<EditTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public EditTeacherCommandValidator(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("FULLNAME_REQUIRED")
                .MaximumLength(150).WithMessage("FULLNAME_MUST_BE_LESS_THAN_150_CHARACTERS");

            RuleFor(x => x.Email)
            .NotEmpty().WithMessage("EMAIL_REQUIRED")
            .EmailAddress().WithMessage("EMAIL_INVALID_FORMAT")
            .MustAsync(BeUniqueEmail).WithMessage("EMAIL_ALREADY_EXISTS");

            RuleFor(x => x.ResumeFile)
                .NotEmpty().WithMessage("RESUME_FILE_REQUIRED");

            RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("PHONE_NUMBER_REQUIRED")
            .Matches(@"^\d{8,15}$").WithMessage("PHONE_NUMBER_INVALID_FORMAT")
            .MustAsync(BeUniquePhone)
            .WithMessage("PHONE_NUMBER_ALREADY_EXISTS");

            RuleFor(x => x.LKCountryId)
            .NotEmpty().WithMessage("COUNTRY_ID_REQUIRED")
            .MustAsync(IsValidCountry).WithMessage("COUNTRY_NOT_FOUND");

            RuleFor(x => x.BerthDate)
                .LessThan(DateTime.Now).WithMessage("INVALID_BIRTH_DATE_FUTURE");

            RuleFor(x => x.NationalityId)
                 .NotEmpty().WithMessage("NATIONALITY_REQUIRED")
                 .MustAsync(IsValidNationality).WithMessage("NATIONALITY_NOT_FOUND");

            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("COUNTRY_CODE_REQUIRED")
                .Matches(@"^\+\d{1,4}$").WithMessage("COUNTRY_CODE_INVALID_FORMAT")
                .MaximumLength(5).WithMessage("COUNTRY_CODE_MAX_LENGTH_5");

            RuleFor(x => x)
                .MustAsync(IsCountryCodeMatchCountry)
                .WithMessage("COUNTRY_CODE_NOT_MATCH_COUNTRY");

            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());
            RuleForEach(x => x.Experience).SetValidator(new ExperienceValidator());
            RuleForEach(x => x.Courses).SetValidator(new CourseValidator());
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
    }

    public class QualificationValidator : AbstractValidator<EditTeacherLkQualificationDto>
    {
        public QualificationValidator()
        {
            RuleFor(x => x.LKQualificationId).NotEmpty();
            RuleFor(x => x.GraduationYear)
                .InclusiveBetween(1900, DateTime.Now.Year).WithMessage("Invalid graduation year");
        }
    }

    public class ExperienceValidator : AbstractValidator<EditTeacherExperienceDto>
    {
        public ExperienceValidator()
        {
            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("Start date cannot be in the future");

            // EndDate لازم موجود لو IsPresent == false
            RuleFor(x => x)
                .Must(x => x.IsPresent || x.EndDate.HasValue)
                .WithMessage("End date is required if experience is not current");

            RuleFor(x => x.EndDate)
                .Must((exp, endDate) => !endDate.HasValue || endDate.Value >= exp.StartDate)
                .WithMessage("End date cannot be before start date");

            RuleFor(x => x.EndDate)
                .Must(endDate => !endDate.HasValue || endDate.Value <= DateTime.UtcNow)
                .WithMessage("End date cannot be in the future");

        }

    }
    public class CourseValidator : AbstractValidator<EditTeacherCourseDto>
    {
        public CourseValidator()
        {
            RuleFor(x => x.StartDate).LessThanOrEqualTo(DateTime.Now);
            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("End date must be after start date");
        }
    }
}