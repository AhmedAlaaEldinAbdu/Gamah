using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;
using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByStudentId
{
    public class GetLessonsByStudentIdResponse
    {
        public TimeSpan? DayStartTime { get; set; }
        public TimeSpan? DayEndTime { get; set; }
        public List<GetStudentLessonsDto> Lessons { get; set; } = new List<GetStudentLessonsDto>();
        public List<TimePeriodDto> Breaks { get; set; } = new();
        public List<TimePeriodDto> Assemblies { get; set; } = new();
        public List<TimePeriodDto> Breakfasts { get; set; } = new();
    }
    public class TimePeriodDto
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }

}
