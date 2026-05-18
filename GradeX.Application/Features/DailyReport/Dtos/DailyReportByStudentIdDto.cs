namespace GradeX.Application.Features.DailyReport.Dtos
{
    public class DailyReportByStudentIdDto 
    {
        public Guid DailyReportId { get; set; }
        public EvaluationLevel AcademicLevel { get; set; }
        public EvaluationLevel BehaviorLevel { get; set; }
        public EvaluationLevel HealthLevel { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ReportNumber { get; set; }
    }
}
