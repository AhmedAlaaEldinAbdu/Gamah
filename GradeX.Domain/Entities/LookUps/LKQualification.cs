namespace GradeX.Domain.Entities.LookUps
{
    public class LKQualification : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<JobAdvertisementQualification> JobAdvertisementQualifications { get; set; } = new HashSet<JobAdvertisementQualification>();
    }
}
