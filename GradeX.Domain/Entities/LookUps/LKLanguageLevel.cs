namespace GradeX.Domain.Entities.LookUps
{
    public class LKLanguageLevel : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<JobAdvertisementLanguage> JobAdvertisementLanguages { get; set; } = new HashSet<JobAdvertisementLanguage>();
    }
}
