namespace GradeX.Domain.Entities.Teachers
{
    public class TechnicalSkill : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid LKLanguageLevelId { get; set; }
        public virtual LKLevel LKLanguageLevel { get; set; }
        public virtual ICollection<TechnicalApp> TechnicalApps { get; set; } = new HashSet<TechnicalApp>();

    }
}
