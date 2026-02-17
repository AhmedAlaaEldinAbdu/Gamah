using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.DailyReport
{
    public class DailyReportStudent : BaseAuditableEntity
    {
        public Guid DailyReportId { get; set; }
        public DailyReport DailyReport { get; set; }

        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public EvaluationLevel AcademicLevel { get; set; }
        public int AcademicStars { get; set; }

        public EvaluationLevel BehaviorLevel { get; set; }
        public int BehaviorStars { get; set; }

        public EvaluationLevel HealthLevel { get; set; }
        public int HealthStars { get; set; }
    }
}
