

using GradeX.Domain.Entities.LookUps;

namespace GradeX.Domain.Entities.School
{
    public class AcademicCalendarStage : BaseAuditableEntity
    {
        public Guid AcademicCalendarId { get; set; }
        public virtual AcademicCalendar AcademicCalendar { get; set; }

        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }
    }
}
