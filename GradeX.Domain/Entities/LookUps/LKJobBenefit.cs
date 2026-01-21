namespace GradeX.Domain.Entities.LookUps
{
    public class LKJobBenefit : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<JobAdvertisementJobBenefit> JobAdvertisementLKJobBenefit { get; set; } = new HashSet<JobAdvertisementJobBenefit>();
    }
}
