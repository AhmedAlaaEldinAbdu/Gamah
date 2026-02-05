
using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetAll
{
    public class GetAllStudentAttendanceQuery : IRequest<ResponseResult<GetAllStudentAttendanceDto>>
    {
        public GetAllStudentAttendanceRequest Request { get; set; }

        public GetAllStudentAttendanceQuery(GetAllStudentAttendanceRequest request)
        {
            Request = request;
        }
    }
}
