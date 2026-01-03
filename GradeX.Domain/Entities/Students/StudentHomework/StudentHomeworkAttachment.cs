

namespace GradeX.Domain.Entities.Students.StudentHomework
{
    public class StudentHomeworkAttachment : BaseAuditableEntity
    {
        public Guid StudentHomeworkId { get; set; }
        public virtual StudentHomework StudentHomework { get; set; }

        public string? FileName { get; set; }
        public string FileUrl { get; set; }
    }
}
