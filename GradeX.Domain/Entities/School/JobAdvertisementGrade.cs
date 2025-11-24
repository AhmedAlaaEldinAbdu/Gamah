namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisementGrade : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public Guid GradeId {  get; set; }
        public virtual Grade Grade { get; set; }
    }
}
