

namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class CreateAttendsListRequest
    {
        public Guid TeacherId { get; set; }

        public DateTime Date { get; set; }
        public AttendanceStatus Status { get; set; }

        // ⭐ وقت التأخير
        public TimeSpan? DelayTime { get; set; }
    }
}
