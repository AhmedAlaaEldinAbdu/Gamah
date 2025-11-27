using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.School
{
    public class JobAdvertismentTechnicalSkills : BaseAuditableEntity
    {
        public Guid JobAdvertismentId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public Guid TechnicalAppId { get; set; }
        public virtual TechnicalApp TechnicalApp { get; set; }
    }
}
