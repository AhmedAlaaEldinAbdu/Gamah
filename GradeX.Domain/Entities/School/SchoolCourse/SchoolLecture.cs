

namespace GradeX.Domain.Entities.School.SchoolCourse
{
    public class SchoolLecture : BaseAuditableEntity
    {
        public Guid SchoolCourseId { get; set; }
        public virtual SchoolCourse SchoolCourse { get; set; }

        public string NameAr { get; set; }

        public string? NameEn { get; set; }

        // اختيارى
        // مدة المحاضرة بالدقائق
        public int? DurationInMinutes { get; set; }

        public LectureSourceType SourceType { get; set; }

        // الفيديو اليدوى
        public string? VideoUrl { get; set; }

        // اسم الفيديو للعرض
        public string? VideoName { get; set; }

        // مدة الفيديو الفعلية بالثوانى
        public int? VideoDurationInSeconds { get; set; }

        // ترتيب المحاضرة داخل الدورة
        public int SortOrder { get; set; }

        // هل المحاضرة متاحة للطلاب
        public bool IsPublished { get; set; } = true;

        public virtual ICollection<SchoolLectureAttachment> Attachments { get; set; }
            = new HashSet<SchoolLectureAttachment>();

        public virtual ICollection<StudentLectureProgress> StudentProgresses { get; set; }
            = new HashSet<StudentLectureProgress>();
    }
}
