namespace GradeX.Domain.Entities.Teachers
{
    public class ExperainceAttachment : BaseAuditableEntity
    {
        public string FilePath { get; set; }
        public Guid ExperainceId { get; set; }
        public virtual Experaince Experaince { get; set; }
    }
}
