
public class TaskStudentDto
{
    public Guid Id { get; set; }
    public List<string> AttachmentUrl { get; set; } = new List<string>();
    public SubmissionStatus? SubmissionStatus { get; set; }


}


