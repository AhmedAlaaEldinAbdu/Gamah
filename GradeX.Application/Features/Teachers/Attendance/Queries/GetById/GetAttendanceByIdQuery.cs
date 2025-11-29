
using GradeX.Application.Features.Teachers.Attendance.Dto;

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetById
{
    public class GetAttendanceByIdQuery : IRequest<ResponseResult<AttendanceDto>>
    {
        public Guid AttendanceId { get; set; }

        public GetAttendanceByIdQuery(Guid attendanceId)
        {
            AttendanceId = attendanceId;
        }
    }
}
