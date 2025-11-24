namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisementLanguage : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }

        public Guid LKLanguageId { get; set; }
        public virtual LKLanguage LKLanguage { get; set; }

        public Guid LKLanguageLevelId { get; set; }
        public virtual LKLanguageLevel LKLanguageLevel { get; set; }
    }
}
