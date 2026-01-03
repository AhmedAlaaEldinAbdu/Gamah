using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByStudentId
{
    public class GetLessonsByStudentIdResponse
    {
        public TimeSpan? DayStartTime { get; set; }
        public TimeSpan? DayEndTime { get; set; }
        public List<GetStudentLessonsDto> Lessons { get; set; } = new List<GetStudentLessonsDto>();
    }
}
