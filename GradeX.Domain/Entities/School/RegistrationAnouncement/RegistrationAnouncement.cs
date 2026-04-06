namespace GradeX.Domain.Entities.School.RegistrationAnouncement
{
    public class RegistrationAnouncement : BaseAuditableEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public RegistrationAnouncementStatus RegistrationAnouncementStatus { get; set; }
        public virtual ICollection<Grade> Grades { get; set; } = new HashSet<Grade>();
    }
}
