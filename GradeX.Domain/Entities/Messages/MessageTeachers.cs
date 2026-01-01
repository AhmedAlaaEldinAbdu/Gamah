using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.Messages
{
    public class MessageTeachers : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid MessageId { get; set; }
        public virtual Message Message { get; set; }
    }
}
