using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.School
{
    public class ApplicationsJobAdvertisement : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }

        public Guid? TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }

        public NoticePeriod NoticePeriod { get; set; }
        public DateTime? NoticePeriodDate { get; set; }

        public bool UseProfileResume { get; set; }
        public string? ProfessionalLicenseFile { get; set; }  //

        public string? ResumeFile { get; set; }
        public string? Note { get; set; }
        public ApplicationStatus ApplicationStatus { get; set; }

   
    }
}
