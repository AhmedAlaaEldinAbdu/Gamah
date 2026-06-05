

namespace GradeX.Domain.Entities.School.SchoolCourse
{
    public class SchoolCourseClassRoom : BaseAuditableEntity
    {
        public Guid SchoolCourseId { get; set; }
        public virtual SchoolCourse SchoolCourse { get; set; }

        public Guid ClassRoomId { get; set; }
        public virtual Classroom ClassRoom { get; set; }
    }
}
