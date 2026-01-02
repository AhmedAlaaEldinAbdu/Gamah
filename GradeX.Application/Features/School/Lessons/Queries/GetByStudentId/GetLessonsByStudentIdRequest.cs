

namespace GradeX.Application.Features.School.Lessons.Queries.GetByStudentId
{
    public class GetLessonsByStudentIdRequest
    {
        public DateTime? Date {  get; set; }
        public string Language { get; set; } = "ar";
    }
}
