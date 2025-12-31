

using GradeX.Domain.Entities.Education;

namespace GradeX.Domain.Entities.School
{
    public class PreparationClassRoom : BaseAuditableEntity
    {
        public Guid PreparationId { get; set; }
        public virtual Preparation Preparation { get; set; }

        public Guid ClassRoomId { get; set; }
        public virtual Classroom ClassRoom { get; set; }
    }
}
