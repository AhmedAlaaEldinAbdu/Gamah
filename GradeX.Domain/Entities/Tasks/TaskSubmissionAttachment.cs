
namespace GradeX.Domain.Entities.Tasks
{
    public class TaskSubmissionAttachment : BaseAuditableEntity
    {
        public Guid TaskStudentId { get; set; }
        public virtual TaskStudent TaskStudent { get; set; }

        public string FileUrl { get; set; }

    }
}
