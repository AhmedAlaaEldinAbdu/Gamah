using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.Create
{
    public class CreateAttendanceValidator : AbstractValidator<CreateAttendanceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CreateAttendanceValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Status)
           .Must(status => Enum.IsDefined(typeof(AttendanceStatus), status))
           .WithMessage(_localizer[_localizer["INVALID_ATTENDANCE_STATUS_VALUE"]]);

            RuleFor(s => s)
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.TeacherId).FirstOrDefault();

               return entity != null;

           }).WithMessage(_localizer[_localizer["TEACHER_NOT_FOUND"]])
          .Must(s =>
          {
              var entity = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().GetAllAsNoTracking(x => !x.IsDeleted && x.TeacherId == s.TeacherId && x.Date == s.Date).FirstOrDefault();

              return entity == null;

          }).WithMessage(_localizer["ADDED_BEFORE"]);


            RuleFor(x => x.CheckOutTime)
            .Must((model, checkOut) =>
            {
                // لو CheckOutTime = null → مفيش مشكلة
                if (checkOut == null)
                    return true;

                // لو CheckInTime = null → مفيش مقارنة يبقى invalid
                if (model.CheckInTime == null)
                    return false;

                // الشرط: وقت الخروج أكبر من وقت الدخول
                return checkOut > model.CheckInTime;
            })
            .WithMessage(_localizer["CheckOutTimeMustBeGreaterThanCheckInTime"]);
        }
    }
}
