namespace GradeX.Domain.Entities.Attendance
{
    public class StudentRequestEarlyLeave : BaseAuditableEntity
    { 
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }

        public Guid AttendanceId { get; set; }
        public virtual Attendance Attendance { get; set; }
        public Guid SchoolBranchId { get; set; }
        public virtual SchoolBranches SchoolBranch { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }

        public string? Reason { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public virtual ICollection<StudentEarlyLeaveAttachment> Attachments { get; set; } = new HashSet<StudentEarlyLeaveAttachment>();
    }
}
