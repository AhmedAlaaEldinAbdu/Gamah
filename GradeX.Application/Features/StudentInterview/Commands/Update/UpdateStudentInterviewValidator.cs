namespace GradeX.Application.Features.StudentInterviews.Commands.Update
{
    public class UpdateStudentInterviewValidator : AbstractValidator<UpdateStudentInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentInterviewValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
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

        }

        // ========================
        // Helpers
        // ========================

        private async Task<bool> InterviewExists(Guid id, CancellationToken ct)
        {
            return await _unitOfWork.Repository<StudentInterview>()
                .ExistsAsync(x => x.Id == id);
        }

    

   }
}