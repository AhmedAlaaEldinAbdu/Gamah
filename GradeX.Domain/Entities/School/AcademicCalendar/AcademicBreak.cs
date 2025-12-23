

namespace GradeX.Domain.Entities.School
{
    public class AcademicBreak : BaseAuditableEntity
    {
        // مواعيد الراحه
        public Guid AcademicCalendarId { get; set; }
        public virtual AcademicCalendar AcademicCalendar { get; set; }
        public TimePeriodScope TimePeriodScope { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public virtual ICollection<AcademicBreakDay> Days { get; set; } = new HashSet<AcademicBreakDay>();
    }
}
