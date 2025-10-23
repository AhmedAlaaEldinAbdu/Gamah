namespace GradeX.Application.Features.SystemSettings.Commands.Update
{
    public class UpdateSystemSettingValidator : AbstractValidator<UpdateSystemSettingCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSystemSettingValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("SYSTEM_SETTINGS_REQUIRED");

            RuleFor(x => x.Dto.OtpDuration)
                .GreaterThan(0).WithMessage("OTP_DURATION_MUST_BE_GREATER_THAN_ZERO")
                .LessThanOrEqualTo(60).WithMessage("OTP_DURATION_CANNOT_EXCEED_30_MINUTES");

            RuleFor(x => x.Dto.SchoolDistance)
                .GreaterThan(0).WithMessage("SCHOOL_DISTANCE_MUST_BE_GREATER_THAN_ZERO")
                .LessThanOrEqualTo(100).WithMessage("SCHOOL_DISTANCE_TOO_LARGE");
        }
    }
}
