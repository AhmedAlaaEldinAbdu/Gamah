

namespace GradeX.Domain.Entities.Students.StudentReminder
{
    public class StudentReminderAttachment : BaseAuditableEntity
    {
        public Guid StudentReminderId { get; set; }
        public virtual StudentReminder StudentReminder { get; set; }

        public string? FileName { get; set; }
        public string FileUrl { get; set; }
    }
}
