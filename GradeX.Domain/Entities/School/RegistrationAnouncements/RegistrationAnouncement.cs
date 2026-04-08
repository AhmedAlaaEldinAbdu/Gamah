namespace GradeX.Domain.Entities.School.RegistrationAnouncements
{
    public class RegistrationAnouncement : BaseAuditableEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public RegistrationAnouncementStatus RegistrationAnouncementStatus { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
        public Guid schoolBranchId { get; set; }
        public virtual ICollection<RegistrationAnouncementGrade> RegistrationAnouncementGrade { get; set; } = new HashSet<RegistrationAnouncementGrade>();
    }
}
