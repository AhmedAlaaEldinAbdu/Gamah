

namespace GradeX.Application.Features.School.AcademicCalendar.Dto
{
    public class CreateAcademicDayScheduleDto
    {
        public List<DayOfWeek> Days { get; set; }

        public TimeSpan DayStartTime { get; set; }
        public TimeSpan DayEndTime { get; set; }
    }
}
