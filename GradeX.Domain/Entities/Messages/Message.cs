using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.Messages
{
    public class Message : BaseAuditableEntity
    {
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public virtual ICollection<MessageTeachers> MessageTeachers { get; set; } = new HashSet<MessageTeachers>();
        public virtual ICollection<MessageAtachment> MessageAtachments { get; set; } = new HashSet<MessageAtachment>();

        public string message { get; set; }


    }
}
