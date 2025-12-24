

using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.AcademicCalendar.Dto.CreateDto
{
    public class CreateAcademicTimePeriodDto
    {
        public TimePeriodScope TimePeriodScope { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public List<DayOfWeek>? Days { get; set; }
    }
}
