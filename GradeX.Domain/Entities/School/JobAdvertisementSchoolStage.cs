namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisementSchoolStage : BaseAuditableEntity
    {
        public Guid JobAdvertisementId {  get; set; }
        public virtual JobAdvertisement JobAdvertisement {  get; set; }
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }

    }
}
