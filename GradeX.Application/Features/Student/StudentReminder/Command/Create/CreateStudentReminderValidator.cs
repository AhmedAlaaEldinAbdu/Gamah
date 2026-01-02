
using GradeX.Application.Features.StudentHomework.Command.Create;

namespace GradeX.Application.Features.Student.StudentReminder.Command.Create
{
    public class CreateStudentReminderValidator : AbstractValidator<CreateStudentReminderCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentReminderValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.SchoolBrancheId)
              .MustAsync(async (schoolId, cancellation) =>
              {
                  if (schoolId == null) return true; // لو مش محدد، يبقى اختياري
                  return await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                      .GetAllNoTracking()
                      .AnyAsync(s => s.Id == schoolId, cancellationToken: cancellation);
              }).WithMessage("School branch not found.");

            RuleFor(x => x.Dto.StudentId)
             .MustAsync(async (studentId, cancellation) =>
             {

                 return await _unitOfWork.Repository<Domain.Entities.Students.Student>()
                     .GetAllNoTracking()
                     .AnyAsync(g => g.Id == studentId, cancellationToken: cancellation);
             }).WithMessage("Student not found.");

            RuleFor(x => x.Dto.StartDate)
            .NotNull()
            .When(x => !x.Dto.IsPermanent)
            .WithMessage("StartDateIsRequired");

            RuleFor(x => x.Dto.EndDate)
            .NotNull()
            .When(x => !x.Dto.IsPermanent)
            .WithMessage("EndDateIsRequired");

            RuleFor(x => x)
                        .Must(x =>
                            x.Dto.IsPermanent ||
                            (x.Dto.StartDate.HasValue &&
                             x.Dto.EndDate.HasValue &&
                             x.Dto.EndDate.Value.Date >= x.Dto.StartDate.Value.Date)
                        )
                        .WithMessage("EndDateMustBeGreaterThanOrEqualStartDate");

        }
    }
}
