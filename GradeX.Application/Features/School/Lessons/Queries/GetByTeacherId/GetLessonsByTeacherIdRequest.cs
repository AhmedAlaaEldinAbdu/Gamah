

namespace GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId
{
    public class GetLessonsByTeacherIdRequest
    {
        public DateTime? Date { get; set; }
        public TimeSpan? Time { get; set; }
        public Guid? ClassroomId { get; set; }
        public Guid? GradeId { get; set; }
    }
}
