

namespace GradeX.Domain.Entities.School.SchoolCourse
{
    // الدورات التدريبيه
    public class SchoolCourse : BaseAuditableEntity
    {
        public string NameAr { get; set; }

        public string? NameEn { get; set; }

        public string? DescriptionAr { get; set; }

        public string? DescriptionEn { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set; }

        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }

        public Guid SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches SchoolBranche { get; set; }

        public int? TotalLectures { get; set; }  // عدد الدروس

        // بالدقائق
        public int? LectureDuration { get; set; } // مدة الدرس

        public string? CoverImage { get; set; }

        public TrainingCourseStatus Status { get; set; } = TrainingCourseStatus.Published;

        public virtual ICollection<SchoolCourseClassRoom> CourseClassRooms { get; set; }
            = new HashSet<SchoolCourseClassRoom>();

        public virtual ICollection<SchoolCourseStudent> CourseStudents { get; set; }
            = new HashSet<SchoolCourseStudent>();

        public virtual ICollection<SchoolLecture> Lectures { get; set; }
            = new HashSet<SchoolLecture>();
    }
}
