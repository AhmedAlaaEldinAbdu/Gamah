namespace GradeX.Domain.Entities.Notes
{
    public class NoteAttachment : BaseAuditableEntity
    {
        public Guid NoteId { get; set; }
        public virtual Note Note { get; set; }
        public string fileUrl { get; set; }
        public string fileName { get; set; }
    }
}
