
namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetStatusByTeacherId
{
    public class GetAttendanceStatusByTeacherIdQuery : IRequest<ResponseResult<GetAttendanceStatusByTeacherIdResponse>>
    {
        public GetAttendanceStatusByTeacherIdRequest Request { get; set; }

        public GetAttendanceStatusByTeacherIdQuery(GetAttendanceStatusByTeacherIdRequest request)
        {
            Request = request;
        }
    }
}
