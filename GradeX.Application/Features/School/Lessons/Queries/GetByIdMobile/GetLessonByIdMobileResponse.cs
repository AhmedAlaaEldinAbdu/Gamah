

using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByIdMobile
{
    public class GetLessonByIdMobileResponse
    {
        public Guid Id { get; set; }
        public Guid? BookId { get; set; }
        public string? BookName { get; set; }
        public Guid SchoolBranchesId { get; set; }
        // عمل الصف
        public int? ClassworkFromPage { get; set; }
        public int? ClassworkToPage { get; set; }
        public string? ClassworkNote { get; set; }
        // الواجب المنزلي
        public int? HomeworkFromPage { get; set; }
        public int? HomeworkToPage { get; set; }
        public string? HomeworkName { get; set; }

        public string? HomeworkNote { get; set; }

        public string? HomeworkDescriptionAr { get; set; }
        public string? HomeworkDescriptionEn { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime Date { get; set; }
        // إرسال الواجب
        public bool IsHomeworkForAllStudents { get; set; }
        public virtual ICollection<LessonsStudentDto> LessonsStudent { get; set; } = new HashSet<LessonsStudentDto>();
        public virtual ICollection<LessonsAttachmentDto>? Attachments { get; set; } = new HashSet<LessonsAttachmentDto>();
}
}
