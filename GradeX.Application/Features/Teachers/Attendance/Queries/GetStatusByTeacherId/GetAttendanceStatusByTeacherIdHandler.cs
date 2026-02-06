
namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetStatusByTeacherId
{
    public class GetAttendanceStatusByTeacherIdHandler(IUnitOfWork _unitOfWork) :
        IRequestHandler<GetAttendanceStatusByTeacherIdQuery, ResponseResult<GetAttendanceStatusByTeacherIdResponse>>
    {
        public async Task<ResponseResult<GetAttendanceStatusByTeacherIdResponse>> Handle(GetAttendanceStatusByTeacherIdQuery request, CancellationToken cancellationToken)
        {
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                          .GetAllAsTracking(x => x.Id == request.Request.TeacherId)
                          .Include(x => x.TeacherAssignments)
                          .FirstOrDefault();

            if (teacher == null)
            {
                return ResponseResult<GetAttendanceStatusByTeacherIdResponse>.Error("TEACHER_NOT_FOUND");
            }

            var date = request.Request.Date ?? DateTime.Now;
            var response = new GetAttendanceStatusByTeacherIdResponse();
            response.TeacherId = request.Request.TeacherId;
            var leave = _unitOfWork.Repository<Domain.Entities.Leaves.Leave>()
                .GetAllAsNoTracking(x => !x.IsDeleted && x.StartDate.Date <= date.Date && x.EndDate.Date >= date.Date && x.LKCountryId == teacher.User.LKCountryId).FirstOrDefault();
            if (leave != null)
                response.LeaveCategory = leave.LeaveCategory;
            else
            {
                var attendace = _unitOfWork.Repository<Domain.Entities.School.Attendance>()
                    .GetAllAsNoTracking(x => !x.IsDeleted && x.TeacherId == request.Request.TeacherId && x.Date.Date == date.Date).FirstOrDefault();

                if (attendace != null)
                    response.Status = attendace.Status;
            }
            return ResponseResult<GetAttendanceStatusByTeacherIdResponse>.Success(response, "RETRIVED_SUCCESSFULLY");
        }
    }
}
