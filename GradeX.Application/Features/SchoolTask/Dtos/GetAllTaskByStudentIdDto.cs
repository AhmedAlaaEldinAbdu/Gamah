

public class GetAllTaskByStudentIdDto : PaginationResultDto
{
    public List<GetTaskByStudentIdDto> GetTaskStatusDto { get; set; } = new List<GetTaskByStudentIdDto>();

}
public class GetTaskByStudentIdDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid TaskStudentId { get; set; }
    public string StudentName { get; set; }
    public SubmissionStatus SubmissionStatus { get; set; }
    public EvaluationGrade? EvaluationGrade { get; set; }

    public Guid? GradeId { get; set; }
    public string? GradeName { get; set; }
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; }
    public Guid MaterialId { get; set; }
    public string MaterialName { get; set; }
    public string Name { get; set; }
    public TaskType TaskType { get; set; }
    public DateTime Date { get; set; }
    public DateTime DeliveryDate { get; set; }
    public int? StartPageNumber { get; set; }
    public int? EndPageNumber { get; set; }
    public string? Description { get; set; }
    public AssignmentType AssignmentType { get; set; }
    public List<string> AttachmentUrls { get; set; } = new List<string>();
    public Guid? TeacherId { get; set; }

    public string TeatcherName { get; set; }
    public Guid SchoolBranchesId { get; set; }


}

