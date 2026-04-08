
public class StudentInterviewDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public Guid SchoolBranchesId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; }
    public Guid? SupervisorId { get; set; }
    public string? Supervisor { get; set; }
    public DateTime InterviewDate { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}


