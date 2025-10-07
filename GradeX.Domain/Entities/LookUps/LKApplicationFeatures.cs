using GradeX.Domain.Common;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKApplicationFeatures : BaseLookupEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<School.School> Schools { get; set; } = new List<School.School>();
    }
}
