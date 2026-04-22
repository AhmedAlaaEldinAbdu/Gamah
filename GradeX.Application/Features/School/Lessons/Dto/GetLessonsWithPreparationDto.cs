

namespace GradeX.Application.Features.School.Lessons.Dto
{
    public class GetLessonsWithPreparationDto
    {
        public Guid LessonId { get; set; }
        public Guid MaterialId { get; set; }
        public string? MaterialName { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public DateTime? Date { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeName { get; set; }
        public Guid? ClassroomId { get; set; }
        public string? ClassroomName { get; set; }
        public LessonPreparationDto? Preparation { get; set; }
    }
}
