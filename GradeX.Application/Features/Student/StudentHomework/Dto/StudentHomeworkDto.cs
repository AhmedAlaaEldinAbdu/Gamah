
namespace GradeX.Application.Features.StudentHomework.Dto
{
    public class StudentHomeworkDto
    {
        public Guid Id { get; set; }
        public Guid? SchoolBrancheId { get; set; }
        // الطالب
        public Guid StudentId { get; set; }
        // المادة
        public Guid MaterialId { get; set; }
        public string? MaterialName {  get; set; }

        public DateTime? CreatedOn { get; set; }

        // المرفقات فقط
        public List<StudentHomeworkAttachmentDto>? Attachments { get; set; } = new List<StudentHomeworkAttachmentDto>();
    }
}
