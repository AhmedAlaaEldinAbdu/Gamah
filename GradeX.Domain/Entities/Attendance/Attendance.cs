using GradeX.Domain.Entities.Students;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Attendance
{
    public class Attendance : BaseAuditableEntity
    {
        public Guid? TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }

        public Guid? StudentId { get; set; }
        public virtual Student? Student { get; set; }
        public DateTime Date { get; set; }

        public TimeSpan? CheckInTime { get; set; }
        public TimeSpan? CheckOutTime { get; set; }

       // Attendance status (Present, Absent, Late, EarlyLeave)
        public AttendanceStatus Status { get; set; }
        public string? EarlyLeaveReason { get; set; } // سبب الخروج المبكرا
        public TimeSpan? EarlyLeaveTime { get; set; } // وقت الخروج المبكر

        // ⭐ وقت التأخير
        public TimeSpan? DelayTime { get; set; }
        public virtual ICollection<RequestEarlyLeave> RequestEarlyLeaves { get; set; } = new HashSet<RequestEarlyLeave>();
        public virtual ICollection<StudentRequestEarlyLeave> StudentRequestEarlyLeaves { get; set; } = new HashSet<StudentRequestEarlyLeave>();

    }
}
