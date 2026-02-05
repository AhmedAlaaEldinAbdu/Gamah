
using GradeX.Application.Features.Student.Attendance.Dto;

namespace GradeX.Application.Features.Student.Attendance.Queries.GetById
{
    public class GetStudentAttendanceByIdQuery : IRequest<ResponseResult<StudentAttendanceDto>>
    {
        public Guid AttendanceId { get; set; }

        public GetStudentAttendanceByIdQuery(Guid attendanceId)
        {
            AttendanceId = attendanceId;
        }
    }
}
