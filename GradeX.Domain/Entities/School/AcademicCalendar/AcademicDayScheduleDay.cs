

namespace GradeX.Domain.Entities.School
{
    public class AcademicDayScheduleDay : BaseAuditableEntity
    {
        public Guid AcademicDayScheduleId { get; set; }
        public virtual AcademicDaySchedule AcademicDaySchedule { get; set; }

        public DayOfWeek Day { get; set; }
    }
}
