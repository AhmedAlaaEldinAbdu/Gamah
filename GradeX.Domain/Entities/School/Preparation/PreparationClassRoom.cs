

using GradeX.Domain.Entities.Education;

namespace GradeX.Domain.Entities.School
{
    public class PreparationClassRoom : BaseAuditableEntity
    {
        public Guid PreparationId { get; set; }
        public Preparation Preparation { get; set; }

        public Guid ClassRoomId { get; set; }
        public Classroom ClassRoom { get; set; }
    }
}
