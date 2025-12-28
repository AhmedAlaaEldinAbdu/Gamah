using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Tasks
{
    public class TaskStudent : BaseAuditableEntity
    {
        public Guid SchoolTaskId { get; set; }
        public virtual SchoolTask SchoolTask { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public SubmissionStatus SubmissionStatus { get; set; }
        public virtual TaskCorrection? TaskCorrection { get; set; }
        public virtual ICollection<TaskSubmissionAttachment> Attachments { get; set; }= new HashSet<TaskSubmissionAttachment>();

    }
}
