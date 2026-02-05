namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherApplicationJob : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid JobAdvertismentId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public NoticePeriod NoticePeriod { get; set; }
        public DateTime? NoticePeriodDate { get; set; }
        public bool UseProfileResume { get; set; }
        public string? ResumeFile { get; set; }
        public string? Note { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    }
}
