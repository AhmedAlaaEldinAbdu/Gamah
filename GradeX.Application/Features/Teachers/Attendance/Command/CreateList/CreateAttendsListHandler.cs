using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Command.CreateList
{
    public class CreateAttendsListHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateAttendsListCommand, ResponseResult<CreateAttendsListResponse>>
    {
        public async Task<ResponseResult<CreateAttendsListResponse>> Handle(CreateAttendsListCommand request, CancellationToken cancellationToken)
        {

            var list = new List<Domain.Entities.Attendance.Attendance>();
            foreach(var item in request.Request)
            {
                var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == item.TeacherId).FirstOrDefault();

                if(teacher == null)
                {
                    return ResponseResult<CreateAttendsListResponse>.Error(_localizer[$"TEACHER_NOT_FOUND{item.TeacherId}"]);
                }
                var attend =  new Domain.Entities.Attendance.Attendance()
                {
                    TeacherId = item.TeacherId,
                    Date = item.Date,
                    Status = item.Status,               
                    DelayTime  = item.DelayTime,                    
                };
                if (item.Status == AttendanceStatus.Present)
                {
                    attend.CheckInTime = teacher.SchoolBranches?.WorkingHoursFrom ?? TimeSpan.Zero;
                    attend.CheckOutTime = teacher.SchoolBranches?.WorkingHoursTo ?? TimeSpan.Zero;
                }
                if (item.Status == AttendanceStatus.Late)
                {
                    // تأمين عدم وجود null
                    var officialStart = teacher.SchoolBranches?.WorkingHoursFrom ?? TimeSpan.Zero;
                    var delay = item.DelayTime ?? TimeSpan.Zero;

                    attend.CheckInTime = officialStart + delay;
                    attend.CheckOutTime = teacher.SchoolBranches?.WorkingHoursTo ?? TimeSpan.Zero;
                }

                list.Add(attend);              

            }
            if (list.Any())
            {
                await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().AddRangeAsync(list);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }

            return ResponseResult<CreateAttendsListResponse>.Success(new CreateAttendsListResponse() , _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
