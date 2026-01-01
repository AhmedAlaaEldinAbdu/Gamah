using GradeX.Domain.Entities.Messages;
using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Notes
{
    public class Note :BaseAuditableEntity
    {
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
         
        public string note {  get; set; }
        public NoteType NoteType { get; set; }

        public virtual ICollection<NoteAttachment> NoteAttachments { get; set; } = new HashSet<NoteAttachment>();

    }
}
