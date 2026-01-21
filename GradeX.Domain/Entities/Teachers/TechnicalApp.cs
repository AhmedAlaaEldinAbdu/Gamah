namespace GradeX.Domain.Entities.Teachers
{
    public class TechnicalApp : BaseAuditableEntity
    {
        public string Name { get; set; }
        public Guid? TechnicalSkillId { get; set; }
        public virtual TechnicalSkill? TechnicalSkill { get; set; }
        public virtual ICollection<JobAdvertismentTechnicalSkills> JobAdvertismentTechnicalSkills { get; set; } = new HashSet<JobAdvertismentTechnicalSkills>();
    }
}
