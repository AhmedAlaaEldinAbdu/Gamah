

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetStatusByTeacherId
{
    public class GetAttendanceStatusByTeacherIdRequest
    {
        public Guid TeacherId { get; set; }
        public DateTime? Date { get; set; }
    }
}
