using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKLevel : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<JobAdvertisementLanguage> JobAdvertisementLanguages { get; set; } = new HashSet<JobAdvertisementLanguage>();
        public virtual ICollection<TeacherLanguage> TeacherLanguages { get; set; } = new HashSet<TeacherLanguage>();

        public virtual ICollection<TechnicalSkill> TechnicalSkills { get; set; } = new HashSet<TechnicalSkill>();

    }
}
