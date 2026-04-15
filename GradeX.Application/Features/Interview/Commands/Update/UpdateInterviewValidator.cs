
namespace GradeX.Application.Features.Interviews.Commands.Update
{
    public class UpdateInterviewValidator : AbstractValidator<UpdateInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


            RuleFor(x => x.Dto.InterviewDate)
                   .NotEmpty().WithMessage("Interview date is required.")
                   .Must(date => date.Date >= DateTime.Now.Date)
                   .WithMessage("Interview date must be today or a future date.");

            // Start Time
            RuleFor(x => x.Dto.StartTime)
                .NotEmpty().WithMessage("Start time is required.");

            // End Time
            RuleFor(x => x.Dto.EndTime)
                .Must((model, endTime) =>
                {
                    if (!endTime.HasValue)
                        return true;

                    return endTime > model.Dto.StartTime;
                })
                .WithMessage("End time must be later than start time.");

            // Combine Date + Time
            RuleFor(x => x)
                .Must(model =>
                {
                    var startDateTime = model.Dto.InterviewDate.Date + model.Dto.StartTime.TimeOfDay;

                    if (model.Dto.EndTime.HasValue)
                    {
                        var endDateTime = model.Dto.InterviewDate.Date + model.Dto.EndTime.Value.TimeOfDay;
                        return endDateTime > startDateTime;
                    }

                    return true;
                })
                .WithMessage("End time must be after the interview start time.");

            // Prevent past scheduling
            RuleFor(x => x)
                .Must(model =>
                {
                    var startDateTime = model.Dto.InterviewDate.Date + model.Dto.StartTime.TimeOfDay;
                    return startDateTime >= DateTime.Now;
                })
                .WithMessage("Interview start time must be in the future.");



        }



    }
}