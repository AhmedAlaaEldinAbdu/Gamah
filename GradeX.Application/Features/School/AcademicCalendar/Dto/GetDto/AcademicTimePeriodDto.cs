

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class AcademicTimePeriodDto
    {
        public Guid Id { get; set; }
        public TimePeriodScope TimePeriodScope { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public List<DayOfWeek>? Days { get; set; }
    }
}
