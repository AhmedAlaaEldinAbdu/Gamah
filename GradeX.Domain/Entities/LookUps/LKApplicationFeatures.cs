namespace GradeX.Domain.Entities.LookUps
{
    public class LKApplicationFeatures : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<SchoolApplicationFeature> SchoolApplicationFeatures { get; set; } = new List<SchoolApplicationFeature>();
    }
}
