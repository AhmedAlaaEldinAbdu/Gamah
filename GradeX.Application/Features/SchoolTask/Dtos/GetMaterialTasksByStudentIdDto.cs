

namespace GradeX.Application.Features.SchoolTask.Dtos
{
    public class GetMaterialTasksByStudentIdDto
    {
        public Guid TaskId { get; set; }
        public Guid TaskStudentId{ get; set; }

        public string TaskName { get; set; }
        public DateTime Date { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int? StartPageNumber { get; set; }
        public int? EndPageNumber { get; set; }
        public string? Description{ get; set; }
        public SubmissionStatus SubmissionStatus { get; set; }
        public EvaluationGrade? EvaluationGrade { get; set; }

        public List<string> TaskAttachments { get; set; } = new();
        public List<TaskSubmissionAttachmentDto> SubmissionAttachments { get; set; } = new();
    }
}
