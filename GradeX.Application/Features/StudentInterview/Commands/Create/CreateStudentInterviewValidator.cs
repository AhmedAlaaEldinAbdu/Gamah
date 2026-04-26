using GradeX.Application.Features.StudentInterviews.Commands.Create;

public class CreateStudentInterviewDtoValidator : AbstractValidator<CreateStudentInterviewCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentInterviewDtoValidator(
        IUnitOfWork unitOfWork,
        IStringLocalizer<SharedResource> localizer)
    {
        _unitOfWork = unitOfWork;

        var now = DateTime.UtcNow;

        // ========================
        // Student
        // ========================
        RuleFor(x => x.Dto.StudentId)
            .NotEmpty().WithMessage(localizer["StudentIdRequired"]);

        // ========================
        // Interview Date
        // ========================
        RuleFor(x => x.Dto.InterviewDate)
            .NotEmpty().WithMessage(localizer["InterviewDateIsRequired"])
            .Must(d => d.Date >= now.Date)
            .WithMessage(localizer["InterviewDateMustBeTodayOrFuture"])
            .LessThanOrEqualTo(now.AddDays(7))
            .WithMessage(localizer["InterviewDateIsn'tValid"]);

        // ========================
        // Start Time
        // ========================
        RuleFor(x => x.Dto.StartTime)
            .NotEmpty().WithMessage(localizer["StartTimeRequired"])
            .Must(t => t != default)
            .WithMessage(localizer["StartTimeInvalid"]);

        // ========================
        // End Time > Start Time
        // ========================
        RuleFor(x => x.Dto.EndTime)
            .Must((model, endTime) =>
            {
                if (!endTime.HasValue)
                    return true;

                return endTime.Value > model.Dto.StartTime;
            })
            .WithMessage(localizer["EndTimeMustBeAfterStartTime"]);

        // ========================
        // 🔥 نفس اليوم (حل مشكلتك)
        // ========================
        RuleFor(x => x)
            .Must(x => x.Dto.StartTime.Date == x.Dto.InterviewDate.Date)
            .WithMessage(localizer["StartTimeMustMatchInterviewDate"]);

        RuleFor(x => x)
            .Must(x => !x.Dto.EndTime.HasValue || x.Dto.EndTime.Value.Date == x.Dto.InterviewDate.Date)
            .WithMessage(localizer["EndTimeMustMatchInterviewDate"]);

        // ========================
        // Start DateTime >= now
        // ========================
        RuleFor(x => x)
            .Must(model =>
            {
                var startDateTime =
                    model.Dto.InterviewDate.Date +
                    model.Dto.StartTime.TimeOfDay;

                return startDateTime >= now;
            })
            .WithMessage(localizer["InterviewMustBeInFuture"]);

        // ========================
        // No duplicate same day
        // ========================
        //    RuleFor(x => x.Dto)
        //        .MustAsync(NoDuplicateSameDay)
        //        .WithMessage(localizer["StudentAlreadyHasInterviewSameDay"]);

        //    // ========================
        //    // 🔥 No overlap
        //    // ========================
        //    RuleFor(x => x.Dto)
        //        .MustAsync(NoOverlap)
        //        .WithMessage(localizer["InterviewTimeOverlaps"]);
        //}

        //// ========================
        //// Helpers
        //// ========================

        //private async Task<bool> StudentExists(Guid studentId, CancellationToken ct)
        //{
        //    return await _unitOfWork.Repository<Student>()
        //        .ExistsAsync(s => s.Id == studentId);
        //}

        //private async Task<bool> NoDuplicateSameDay(CreateStudentInterviewDto dto, CancellationToken ct)
        //{
        //    var day = dto.InterviewDate.Date;

        //    return !await _unitOfWork.Repository<StudentInterview>()
        //        .ExistsAsync(i =>
        //            i.StudentId == dto.StudentId &&
        //            i.InterviewDate.Date == day);
        //}

        //private async Task<bool> NoOverlap(CreateStudentInterviewDto dto, CancellationToken ct)
        //{
        //    if (!dto.EndTime.HasValue)
        //        return true;

        //    var start = dto.InterviewDate.Date + dto.StartTime.TimeOfDay;
        //    var end = dto.InterviewDate.Date + dto.EndTime.Value.TimeOfDay;

        //    return !await _unitOfWork.Repository<StudentInterview>()
        //        .ExistsAsync(i =>
        //            i.StudentId == dto.StudentId &&
        //            i.InterviewDate.Date == dto.InterviewDate.Date &&
        //            (
        //                // overlap cases
        //                (start >= (i.InterviewDate + i.StartTime.TimeOfDay) &&
        //                 start < (i.InterviewDate + i.EndTime.Value.TimeOfDay))
        //                ||
        //                (end > (i.InterviewDate + i.StartTime.TimeOfDay) &&
        //                 end <= (i.InterviewDate + i.EndTime.Value.TimeOfDay))
        //                ||
        //                (start <= (i.InterviewDate + i.StartTime.TimeOfDay) &&
        //                 end >= (i.InterviewDate + i.EndTime.Value.TimeOfDay))
        //            )
        //        );
        //}
    }
}