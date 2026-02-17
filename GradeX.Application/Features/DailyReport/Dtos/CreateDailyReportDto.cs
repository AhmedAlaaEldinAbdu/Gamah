
public class CreateDailyReportDto
{
    public Guid TeacherId { get; set; }
    public Guid ClassroomId { get; set; }
    public AssignmentType AssignmentType { get; set; }
    public Guid GradeId { get; set; }
    public EvaluationLevel AcademicLevel { get; set; }
    public EvaluationLevel BehaviorLevel { get; set; }
    public EvaluationLevel HealthLevel { get; set; }
    public List<Guid> StudentIds { get; set; } = new List<Guid>();


}


