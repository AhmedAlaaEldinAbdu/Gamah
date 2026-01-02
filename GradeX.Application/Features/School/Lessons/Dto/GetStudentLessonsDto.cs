

namespace GradeX.Application.Features.School.Lessons.Dto
{
    public class GetStudentLessonsDto
    {
        public Guid LessonId { get; set; }
        public Guid MaterialId { get; set; }
        public string? MaterialName { get; set; }
        public Guid? TeacherId { get; set; }
        public string? TeacherName { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public DateTime? Date { get; set; }
    }
}
