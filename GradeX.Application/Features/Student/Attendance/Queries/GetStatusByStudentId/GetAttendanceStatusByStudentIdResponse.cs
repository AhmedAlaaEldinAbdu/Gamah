

namespace GradeX.Application.Features.Student.Attendance.Queries.GetStatusByStudentId
{
    public class GetAttendanceStatusByStudentIdResponse
    {
        public Guid StudentId { get; set; }
        public AttendanceStatus? Status { get; set; }

        public LeaveCategory? LeaveCategory { get; set; }
    }
}
