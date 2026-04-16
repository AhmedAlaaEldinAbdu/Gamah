namespace GradeX.Application.Features.School.Lessons.Dto
{
    public class LessonDto
    {
        public Guid Id { get; set; }
        public Guid MaterialId { get; set; }
        public string MaterialNameAr { get; set; }
        public string MaterialNameEn { get; set; }
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; }
        public Guid? BookId { get; set; }
        public string? BookName { get; set; }
        public string? BookNote { get; set; }

        public Guid SchoolBranchesId { get; set; }
        // عمل الصف
        public int? ClassworkFromPage { get; set; }
        public int? ClassworkToPage { get; set; }
        public string? ClassworkNote { get; set; }

        // الواجب المنزلي
        public int? HomeworkFromPage { get; set; }
        public int? HomeworkToPage { get; set; }
        public string? HomeworkName { get; set; }

        public string? HomeworkDescription { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime Date { get; set; }
        public Guid GradeId { get; set; }
        public string GradeNameAr { get; set; }
        public string GradeNameEn { get; set; }
        public Guid ClassroomId { get; set; }
        public string ClassroomNameAr { get; set; }
        public string ClassroomNameEn { get; set; }
        // إرسال الواجب
        public bool IsHomeworkForAllStudents { get; set; }
        public virtual ICollection<LessonsStudentDto> LessonsStudent { get; set; } = new HashSet<LessonsStudentDto>();
        public virtual ICollection<LessonsAttachmentDto>? Attachments { get; set; } = new HashSet<LessonsAttachmentDto>();
    }
    public class LessonsStudentDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
    }
    public class LessonsAttachmentDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
    }
}
