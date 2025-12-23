

namespace GradeX.Domain.Entities.School
{
    public class AcademicBreakfast : BaseAuditableEntity
    {
        // الفطور

        public Guid AcademicCalendarId { get; set; }
        public virtual AcademicCalendar AcademicCalendar { get; set; }
        public TimePeriodScope TimePeriodScope { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public virtual ICollection<AcademicBreakfastDay> Days { get; set; } = new HashSet<AcademicBreakfastDay>();

    }
}
