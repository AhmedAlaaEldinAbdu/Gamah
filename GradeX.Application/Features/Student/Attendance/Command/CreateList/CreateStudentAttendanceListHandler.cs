using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Command.CreateList
{
    public class CreateStudentAttendanceListHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<CreateStudentAttendanceListCommand, ResponseResult<CreateStudentAttendanceListResponse>>
    {
        public async Task<ResponseResult<CreateStudentAttendanceListResponse>> Handle(CreateStudentAttendanceListCommand request, CancellationToken cancellationToken)
        {

            var list = new List<Domain.Entities.Attendance.Attendance>();
            foreach(var item in request.Request)
            {
                var student = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == item.StudentId).FirstOrDefault();

                if(student == null)
                {
                    return ResponseResult<CreateStudentAttendanceListResponse>.Error(_localizer[$"SrudentNotFound{item.StudentId}"]);
                }
                var attend =  new Domain.Entities.Attendance.Attendance()
                {
                    StudentId = item.StudentId,
                    Date = item.Date,
                    Status = item.Status,               
                    DelayTime  = item.DelayTime,                    
                };
                if (item.Status == AttendanceStatus.Present)
                {
                    attend.CheckInTime = student.SchoolBranches?.WorkingHoursFrom ?? TimeSpan.Zero;
                    attend.CheckOutTime = student.SchoolBranches?.WorkingHoursTo ?? TimeSpan.Zero;
                }
                if (item.Status == AttendanceStatus.Late)
                {
                    // تأمين عدم وجود null
                    var officialStart = student.SchoolBranches?.WorkingHoursFrom ?? TimeSpan.Zero;
                    var delay = item.DelayTime ?? TimeSpan.Zero;

                    attend.CheckInTime = officialStart + delay;
                    attend.CheckOutTime = student.SchoolBranches?.WorkingHoursTo ?? TimeSpan.Zero;
                }

                list.Add(attend);              

            }
            if (list.Any())
            {
                await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().AddRangeAsync(list);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }

            return ResponseResult<CreateStudentAttendanceListResponse>.Success(new CreateStudentAttendanceListResponse() , _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
