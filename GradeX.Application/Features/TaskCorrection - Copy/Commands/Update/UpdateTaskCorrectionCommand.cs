
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.TaskCorrections.Commands.Update
{
    public class UpdateTaskCorrectionTeacherCommand : IRequest<TeacherResponseResult<TaskCorrectionDto>>
    {
        public Guid Id { get; set; }

        public Guid TaskStudentId { get; set; }
        public CorrectionType CorrectionType { get; set; }
        public decimal? StudentScore { get; set; }
        public decimal? MaxScore { get; set; }
        public EvaluationGrade? EvaluationGrade { get; set; }
        public string? Feedback { get; set; }
        public List<IFormFile> Attachment { get; set; } = new List<IFormFile>();
    }
}