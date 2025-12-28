
using Microsoft.AspNetCore.Http;

public class TaskCorrectionDto
{
    public Guid Id { get; set; }
    public Guid TaskStudentId { get; set; }
    public CorrectionType CorrectionType { get; set; }
    public decimal? StudentScore { get; set; }
    public decimal? MaxScore { get; set; }
    public EvaluationGrade? EvaluationGrade { get; set; }
    public string? Feedback { get; set; }
    public List<string> AttachmentUrl { get; set; } = new List<string>();
}


