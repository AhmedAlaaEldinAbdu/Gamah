
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.SchoolTasks.Commands.Update
{
    public class UpdateSchoolTaskTeacherCommand : IRequest<TeacherResponseResult<SchoolTaskDto>>
    {
        public Guid Id { get; set; }
        public Guid SchoolBranchesId { get; set; }
        public Guid GradeId { get; set; }
        public Guid ClassroomId { get; set; }
        public Guid MaterialId { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public TaskType TaskType { get; set; }
        public DateTime Date { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int? StartPageNumber { get; set; }
        public int? EndPageNumber { get; set; }
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public AssignmentType AssignmentType { get; set; }
        public List<string> AttachmentUrls { get; set; } = new List<string>();
        public List<IFormFile> Attachment { get; set; } = new List<IFormFile>();
        public List<Guid> StudentIds { get; set; } = new List<Guid>();

    }
}