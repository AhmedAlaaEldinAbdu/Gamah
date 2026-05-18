
namespace GradeX.Application.Features.School.Lessons.Dto
{
    public class GetTeacherLessonsDto
    {
        public Guid LessonId { get; set; }
        public Guid MaterialId { get; set; }
        public string? MaterialName { get; set; }
        public Guid ClassroomId { get; set; }
        public string ClassroomName { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public DateTime? Date { get; set; }

        public Guid? BookId { get; set; }
        public string? BookName { get; set; }
        // عمل الصف
        public int? ClassworkFromPage { get; set; }
        public int? ClassworkToPage { get; set; }
        public int? HomeworkFromPage { get; set; }
        public int? HomeworkToPage { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeName { get; set; }
        public bool IsEdited { get; set; }

    }
}
