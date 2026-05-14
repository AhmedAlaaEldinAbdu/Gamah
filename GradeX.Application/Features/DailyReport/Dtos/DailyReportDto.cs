
public class DailyReportDto
{
    public Guid Id { get; set; }
    public Guid TeacherId { get; set; }
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; }
    public string? ReportNumber { get; set; }
    public AssignmentType AssignmentType { get; set; }
    public Guid GradeId { get; set; }
    public string GradeName { get; set; }

    public EvaluationLevel AcademicLevel { get; set; }
    public EvaluationLevel BehaviorLevel { get; set; }
    public EvaluationLevel HealthLevel { get; set; }
    public List<studentReport> Students{ get; set; } = new List<studentReport>();

}
public class studentReport
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string StudentPicture { get; set; }

}

