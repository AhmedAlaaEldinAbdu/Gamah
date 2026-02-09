using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetByStudentId;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId
{
    public class GetLessonsByTeacherIdResponse
    {
        public TimeSpan? DayStartTime { get; set; }
        public TimeSpan? DayEndTime { get; set; }
        public List<GetTeacherLessonsDto> Lessons { get; set; } = new List<GetTeacherLessonsDto>();
    }
}
