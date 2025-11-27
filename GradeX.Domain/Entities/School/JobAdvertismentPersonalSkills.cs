using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.School
{
    public class JobAdvertismentPersonalSkills : BaseAuditableEntity
    {
        public Guid JobAdvertismentId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public Guid PersonalSkillsId { get; set; }
        public virtual PersonalSkills PersonalSkills { get; set; }
    }
}
