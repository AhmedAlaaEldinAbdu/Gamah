namespace GradeX.Domain.Entities.Attendance
{
    public class EarlyLeaveAttachment : BaseAuditableEntity
    {
        public Guid RequestEarlyLeaveId { get; set; }
        public virtual RequestEarlyLeave RequestEarlyLeave { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
