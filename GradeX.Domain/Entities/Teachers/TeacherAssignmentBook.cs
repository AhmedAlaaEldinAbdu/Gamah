using GradeX.Domain.Entities.Books;

namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherAssignmentBook : BaseEntity
    {
        public Guid TeacherAssignmentId { get; set; }
        public virtual TeacherAssignment TeacherAssignment { get; set; }

        public Guid BookId { get; set; }
        public virtual Book Book { get; set; }
    }

}
