

namespace GradeX.Application.Features.School.Lessons.Queries.GetLessonsWithPreparation
{
    public class GetLessonsWithPreparationRequest
    {
        public DateTime? Date { get; set; }
        public TimeSpan? Time { get; set; }
        public Guid? ClassroomId { get; set; }
        public Guid? GradeId { get; set; }
    }
}
