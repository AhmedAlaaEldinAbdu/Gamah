using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.School.Lessons.Dto
{
    public class CreateLessonDto
    {
        public Guid MaterialId { get; set; }
        public Guid TeacherId { get; set; }
        public Guid? BookId { get; set; }
        public Guid SchoolBranchesId { get; set; }
        // عمل الصف
        public int? ClassworkFromPage { get; set; }
        public int? ClassworkToPage { get; set; }
        // الواجب المنزلي
        public int? HomeworkFromPage { get; set; }
        public int? HomeworkToPage { get; set; }
        public string? HomeworkDescriptionAr { get; set; }
        public string? HomeworkDescriptionEn { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime Date { get; set; }
        public Guid LKSchoolStageId { get; set; }
        public Guid ClassroomId { get; set; }
        // إرسال الواجب
        public bool IsHomeworkForAllStudents { get; set; }
        public virtual ICollection<CreateLessonsStudentDto> LessonsStudent { get; set; } = new HashSet<CreateLessonsStudentDto>();
        public virtual ICollection<CreateLessonsAttachmentDto>? Attachments { get; set; } = new HashSet<CreateLessonsAttachmentDto>();
    }
    public class CreateLessonsStudentDto
    {
        public Guid StudentId { get; set; }
    }
    public class CreateLessonsAttachmentDto
    {
        public string FileName { get; set; }
        public string OldFile { get; set; }
        public FormFile FileUrl { get; set; }
    }
}
