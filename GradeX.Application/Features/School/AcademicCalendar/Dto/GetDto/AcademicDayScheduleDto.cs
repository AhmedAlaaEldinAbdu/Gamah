
namespace GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto
{
    public class AcademicDayScheduleDto
    {
        public Guid Id { get; set; }   
        public List<DayOfWeek> Days { get; set; }

        public TimeSpan DayStartTime { get; set; }
        public TimeSpan DayEndTime { get; set; }
    }
}
