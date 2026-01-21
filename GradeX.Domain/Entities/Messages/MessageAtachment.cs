namespace GradeX.Domain.Entities.Messages
{
    public class MessageAtachment : BaseAuditableEntity
    {
        public Guid MessageId { get; set; }
        public virtual Message Message { get; set; }

        public string fileUrl {  get; set; }
        public string fileName { get; set; }
    }
}
