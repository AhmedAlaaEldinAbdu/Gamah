namespace GradeX.Domain.Entities.Teachers
{
    public class ExperainceStage : BaseAuditableEntity
    {
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }
        public Guid ExperainceId { get; set; }
        public virtual Experaince Experaince { get; set; }
    }
}
