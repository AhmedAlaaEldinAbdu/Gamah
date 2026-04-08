using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Messages
{
    public class Message : BaseAuditableEntity
    {
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public Guid? StudentId { get; set; }
        public virtual Student? Student { get; set; }
        public Guid? TeacherId { get; set; }
        public virtual Teachers.Teacher? Teacher { get; set; }
        public virtual ICollection<MessageTeachers> MessageTeachers { get; set; } = new HashSet<MessageTeachers>();
        public virtual ICollection<MessageAtachment> MessageAtachments { get; set; } = new HashSet<MessageAtachment>();
        public virtual ICollection<MessageStudents> MessageStudents { get; set; } = new HashSet<MessageStudents>();
        public Guid? GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid? ClassroomId { get; set; }
        public virtual Classroom Classroom { get; set; }

        public string message { get; set; }
        public SendType? SendType { get; set; }


    }
}
