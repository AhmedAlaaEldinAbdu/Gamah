namespace GradeX.Domain.Entities.Attendance
{
    public class RequestEarlyLeave : BaseAuditableEntity
    { 
        public Guid TeacherId { get; set; }
        public virtual Teachers.Teacher Teacher { get; set; }
        
        public Guid SchoolBranchId { get; set; }
        public virtual SchoolBranches SchoolBranch { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }

        public string Reason { get; set; }
        public virtual ICollection<EarlyLeaveAttachment> Attachments { get; set; } = new HashSet<EarlyLeaveAttachment>();
    }
}
