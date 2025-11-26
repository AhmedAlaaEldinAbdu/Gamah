using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.School
{
    public class ApplicationsJobAdvertisement : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }

        public Guid? TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }

    }
}
