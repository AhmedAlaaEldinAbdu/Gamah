namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisementQualification : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }

        public Guid LKQualificationId { get; set; }
        public virtual LKQualification LKQualification { get; set; }
    }
}
