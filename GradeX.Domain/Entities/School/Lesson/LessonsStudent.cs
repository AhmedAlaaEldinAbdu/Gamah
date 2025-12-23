using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.School.Lesson
{
    public class LessonsStudent : BaseAuditableEntity
    {
        public Guid LessonsId { get; set; }
        public virtual Lessons Lessons { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
    }
}
