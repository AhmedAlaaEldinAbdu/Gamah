namespace GradeX.Domain.Entities.School
{
    public class JobAdvertismentMaterial : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set; }
    }
}
