namespace GradeX.Domain.Entities.LookUps
{
    public class LKAdministrativePosition : BaseLookupEntity
    {
        public QualificationType QualificationType { get; set; } //نوع الوظيفة
        public bool IsSeed { get; set; }
        public virtual ICollection<JobAdvertisement> JobAdvertisements { get; set; } = new HashSet<JobAdvertisement>();
    }
}
