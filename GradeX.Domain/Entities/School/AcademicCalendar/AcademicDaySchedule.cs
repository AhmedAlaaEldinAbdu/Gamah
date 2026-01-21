

namespace GradeX.Domain.Entities.School
{

    public class AcademicDaySchedule : BaseAuditableEntity
    {
        // مواعيد اليوم الدراسي

        public Guid AcademicCalendarId { get; set; }
        public virtual AcademicCalendar AcademicCalendar {  get; set; }
        public virtual ICollection<AcademicDayScheduleDay> Days { get; set; } = new HashSet<AcademicDayScheduleDay>();

        public TimeSpan DayStartTime { get; set; }
        public TimeSpan DayEndTime { get; set; }
    }
}
