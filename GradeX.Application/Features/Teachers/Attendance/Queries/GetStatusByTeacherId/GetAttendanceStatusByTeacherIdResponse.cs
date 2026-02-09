

namespace GradeX.Application.Features.Teachers.Attendance.Queries.GetStatusByTeacherId
{
    public class GetAttendanceStatusByTeacherIdResponse
    {
        public Guid TeacherId { get; set; }
        public AttendanceStatus? Status { get; set; }

        public LeaveCategory? LeaveCategory { get; set; }
    }
}
