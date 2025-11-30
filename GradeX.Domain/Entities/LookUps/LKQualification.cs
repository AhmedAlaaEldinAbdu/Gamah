using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKQualification : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public DateTime? GraduationYear { get; set; }
        public string? College { get; set; }
        public string? Specialty { get; set; }
        public string? certificateUrl { get; set; }
        public QualificationStudyType? QualificationStudyType { get; set; }
        public Guid? TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }
        public virtual ICollection<JobAdvertisementQualification> JobAdvertisementQualifications { get; set; } = new HashSet<JobAdvertisementQualification>();
    }
}
