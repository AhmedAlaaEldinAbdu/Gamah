using GradeX.Application.Features.Teachers.Command.Edit;

namespace GradeX.Application.Features.Teachers.Validators
{
    public class EditTeacherCommandValidator : AbstractValidator<EditTeacherCommand>
    {
        public EditTeacherCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required")
                .MaximumLength(150).WithMessage("Full Name must be less than 150 characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\d+$").WithMessage("Phone number must contain only digits");

            RuleFor(x => x.LKCountryId)
                .NotEmpty().WithMessage("Country is required");

            RuleFor(x => x.BerthDate)
                .LessThan(DateTime.Now).WithMessage("Birthdate cannot be in the future");

            RuleFor(x => x.NationalityId)
                .NotEmpty().WithMessage("Nationality is required");

            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());
            RuleForEach(x => x.Experience).SetValidator(new ExperienceValidator());
            RuleForEach(x => x.Courses).SetValidator(new CourseValidator());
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