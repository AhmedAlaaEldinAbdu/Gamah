using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Notes
{
    public class Note :BaseAuditableEntity
    {
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public Guid? StudentId { get; set; }
        public virtual Student? Student { get; set; }
        public Guid? TeacherId { get; set; }
        public virtual Teachers.Teacher? Teacher { get; set; }
        public string note {  get; set; }
        public NoteType NoteType { get; set; }
        public Guid? GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid? ClassroomId { get; set; }
        public virtual Classroom Classroom { get; set; }
        public virtual ICollection<NoteStudents> NoteStudents { get; set; } = new HashSet<NoteStudents>();
        public SendType? SendType { get; set; }
        public virtual ICollection<NoteAttachment> NoteAttachments { get; set; } = new HashSet<NoteAttachment>();

    }
}
