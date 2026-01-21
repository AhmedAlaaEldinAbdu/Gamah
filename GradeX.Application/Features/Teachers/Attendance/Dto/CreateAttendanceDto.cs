
namespace GradeX.Application.Features.Teachers.Attendance.Dto
{
    public class CreateAttendanceDto
    {
        public Guid TeacherId { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }

        // Attendance status (Present, Absent, Late, EarlyLeave)
        public AttendanceStatus Status { get; set; }

        public string? EarlyLeaveReason { get; set; } // سبب الخروج المبكرا
        public TimeSpan? EarlyLeaveTime { get; set; }

        // ⭐ وقت التأخير
        public TimeSpan? DelayTime { get; set; }
    }
}
