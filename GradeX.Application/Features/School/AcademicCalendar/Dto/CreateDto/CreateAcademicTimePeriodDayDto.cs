

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.CreateDto
{
    public class CreateAcademicTimePeriodDayDto
    {
        public List<DayOfWeek> Days { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
