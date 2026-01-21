

public class GetTaskStatusbyIdDto : PaginationResultDto
{
    public List<GetTaskStatusDto> GetTaskStatusDto { get; set; } = new List<GetTaskStatusDto>();
    public int TotalTaskNumber { get; set; }
    public int CorrectTaskNumber { get; set; }
}
public class GetTaskStatusDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid TaskStudentId { get; set; }
    public string StudentName { get; set; }
    public SubmissionStatus SubmissionStatus { get; set; }

}

