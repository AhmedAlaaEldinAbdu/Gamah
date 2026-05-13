public class GetAllDailyReportsQuery : IRequest<TeacherResponseResult<GetAllDailyReportDto>>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public DateTime? Date { get; set; }
    public Guid? StudentId { get; set; }
    public Guid? TeacherId { get; set; }
    public Guid? ClassroomId { get; set; }
    public Guid? GradeId { get; set; }

    public EvaluationLevel? AcademicLevel { get; set; }
    public EvaluationLevel? BehaviorLevel { get; set; }
    public EvaluationLevel? HealthLevel { get; set; }

    public string? Search { get; set; }

}