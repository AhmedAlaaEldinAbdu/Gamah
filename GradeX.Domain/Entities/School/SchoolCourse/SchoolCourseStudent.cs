

namespace GradeX.Domain.Entities.School.SchoolCourse
{
    public class SchoolCourseStudent : BaseAuditableEntity
    {
        public Guid SchoolCourseId { get; set; }
        public virtual SchoolCourse SchoolCourse { get; set; }

        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
    }
}
