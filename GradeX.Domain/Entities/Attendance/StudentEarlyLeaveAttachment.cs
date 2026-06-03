namespace GradeX.Domain.Entities.Attendance
{
    public class StudentEarlyLeaveAttachment : BaseAuditableEntity
    {
        public Guid StudentRequestEarlyLeaveId { get; set; }
        public virtual StudentRequestEarlyLeave StudentRequestEarlyLeave { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
