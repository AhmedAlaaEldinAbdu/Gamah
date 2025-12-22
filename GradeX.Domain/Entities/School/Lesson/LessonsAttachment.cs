namespace GradeX.Domain.Entities.School.Lesson
{
    public class LessonsAttachment : BaseAuditableEntity
    {
        public Guid LessonsId { get; set; }
        public virtual Lessons Lessons { get; set; }
        public string FileUrl { get; set; }
        public string FileName { get; set; }
    }
}
