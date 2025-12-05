

namespace GradeX.Application.Features.School.School.Command.UpdateWorkingHours
{
    public class UpdateWorkingHoursValidator : AbstractValidator<UpdateWorkingHoursCommand>
    {
        public UpdateWorkingHoursValidator() 
        {
            RuleFor(x => x.Request.WorkingHoursTo)
            .Must((model, checkOut) =>
            {
                // لو CheckOutTime = null → مفيش مشكلة
                if (checkOut == null)
                    return true;

                // لو CheckInTime = null → مفيش مقارنة يبقى invalid
                if (model.Request.WorkingHoursFrom == null)
                    return false;

                // الشرط: وقت الخروج أكبر من وقت الدخول
                return checkOut > model.Request.WorkingHoursFrom;
            })
            .WithMessage("Check-out time must be greater than check-in time.");
        }
    }
}
