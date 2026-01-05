using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKTeacherLevel : BaseLookupEntity
    {
        public bool IsSeed { get; set; }
        public virtual ICollection<Experaince> Experainces { get; set; } = new HashSet<Experaince>();

        public virtual ICollection<JobAdvertisement> JobAdvertisements { get; set; } = new HashSet<JobAdvertisement>();
    }
}
