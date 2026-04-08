using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.Create
{
    public class CreateStudentAttendanceValidator : AbstractValidator<CreateStudentAttendanceDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentAttendanceValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Status)
           .Must(status => Enum.IsDefined(typeof(AttendanceStatus), status))
           .WithMessage("Invalid AttendanceStatus value.");
            RuleFor(s => s)
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.StudentId).FirstOrDefault();

               return entity != null;

           }).WithMessage("StudentNotFound")
          .Must(s =>
          {
              var entity = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().GetAllAsNoTracking(x => !x.IsDeleted && x.StudentId == s.StudentId && x.Date == s.Date).FirstOrDefault();

              return entity == null;

          }).WithMessage("AddedBefore");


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
            .WithMessage("Check-out time must be greater than check-in time.");
        }
    }
}
