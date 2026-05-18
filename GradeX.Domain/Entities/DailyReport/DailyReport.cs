using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.DailyReports
{
    public class DailyReport : BaseAuditableEntity
    {
        public string? ReportNumber { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid TeacherId { get; set; }

        public virtual Classroom Classroom { get; set; }
        public Guid ClassroomId { get; set; }
        public AssignmentType AssignmentType { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid GradeId { get; set; }
        public EvaluationLevel AcademicLevel { get; set; }
        public EvaluationLevel BehaviorLevel { get; set; }
        public EvaluationLevel HealthLevel { get; set; }
        public virtual ICollection<DailyReportStudent> DailyReportStudents { get; set; } = new List<DailyReportStudent>();
    }
}
