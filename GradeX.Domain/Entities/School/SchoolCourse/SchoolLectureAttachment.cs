
namespace GradeX.Domain.Entities.School.SchoolCourse
{
    public class SchoolLectureAttachment : BaseAuditableEntity
    {
        public Guid SchoolLectureId { get; set; }
        public virtual SchoolLecture SchoolLecture { get; set; }

        public string? FileName { get; set; }

        public string FileUrl { get; set; }
        // بالكيلوبايت مثلا
        public long? FileSize { get; set; }
    }
}
