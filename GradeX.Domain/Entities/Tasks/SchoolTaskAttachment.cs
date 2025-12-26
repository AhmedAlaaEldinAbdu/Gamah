namespace GradeX.Domain.Entities.Tasks
{
    public class SchoolTaskAttachment : BaseAuditableEntity
    {
        public Guid SchoolTaskId { get; set; }
        public SchoolTask SchoolTask { get; set; }
        public string FileUrl { get; set; }

    }
}
