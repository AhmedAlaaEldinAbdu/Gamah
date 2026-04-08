using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Messages
{
    public class MessageStudents : BaseAuditableEntity
    {
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public Guid MessageId { get; set; }
        public virtual Message Message { get; set; }
    }
}
