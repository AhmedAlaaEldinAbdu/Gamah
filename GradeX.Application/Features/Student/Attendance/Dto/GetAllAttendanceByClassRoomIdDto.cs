

namespace GradeX.Application.Features.Student.Attendance.Dto
{
    public class GetAllAttendanceByClassRoomIdDto
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public string? ProfilePicture {  get; set; }

        public DateTime? Date { get; set; }
        public Guid? AttendanceId { get; set; }
        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }

        // Attendance status (Present, Absent, Late, EarlyLeave)
        public AttendanceStatus? Status { get; set; }

        public string? EarlyLeaveReason { get; set; } // سبب الخروج المبكرا
        public TimeSpan? EarlyLeaveTime { get; set; } // 

        // ⭐ وقت التأخير
        public TimeSpan? DelayTime { get; set; }

    }
}
