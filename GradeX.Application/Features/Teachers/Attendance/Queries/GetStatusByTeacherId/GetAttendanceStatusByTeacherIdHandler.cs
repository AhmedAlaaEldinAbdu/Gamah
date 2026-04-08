
using GradeX.Application.Common.Response.Exceptions;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetStatusByTeacherId
{
    public class GetAttendanceStatusByTeacherIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetAttendanceStatusByTeacherIdQuery, TeacherResponseResult<GetAttendanceStatusByTeacherIdResponse>>
    {
        public async Task<TeacherResponseResult<GetAttendanceStatusByTeacherIdResponse>> Handle(GetAttendanceStatusByTeacherIdQuery request, CancellationToken cancellationToken)
        {
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                          .GetAllAsTracking(x => x.Id == request.Request.TeacherId)
                          .Include(x => x.TeacherAssignments)
                          .FirstOrDefault();

            if (teacher == null)
            {
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);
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
                var attendace = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                    .GetAllAsNoTracking(x => !x.IsDeleted && x.TeacherId == request.Request.TeacherId && x.Date.Date == date.Date).FirstOrDefault();

                if (attendace != null)
                    response.Status = attendace.Status;
            }
            return TeacherResponseResult<GetAttendanceStatusByTeacherIdResponse>.Success(response, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
