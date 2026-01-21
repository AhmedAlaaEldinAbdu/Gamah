namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisementJobBenefit : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public Guid LKJobBenefitId { get; set; }
        public virtual LKJobBenefit LKJobBenefit { get; set; }
    }
}
