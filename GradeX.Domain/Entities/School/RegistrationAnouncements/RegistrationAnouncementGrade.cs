namespace GradeX.Domain.Entities.School.RegistrationAnouncements
{
    public class RegistrationAnouncementGrade : BaseAuditableEntity
    {
        public virtual RegistrationAnouncement RegistrationAnouncement { get; set; }
        public Guid RegistrationAnouncementId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid GradeId { get; set; }
    }
}
