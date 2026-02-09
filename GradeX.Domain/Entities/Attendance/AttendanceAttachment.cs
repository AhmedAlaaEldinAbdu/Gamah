namespace GradeX.Domain.Entities.Attendance
{
    public class AttendanceAttachment : BaseAuditableEntity
    {
        public Guid AttendanceId { get; set; }
        public virtual Attendance Attendance { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
