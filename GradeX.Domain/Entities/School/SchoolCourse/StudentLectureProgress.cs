

namespace GradeX.Domain.Entities.School.SchoolCourse
{
    //تقدم الطالب فى المحاضرة
    public class StudentLectureProgress : BaseAuditableEntity
    {
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }

        public Guid SchoolLectureId { get; set; }
        public virtual SchoolLecture SchoolLecture { get; set; }

        // الطالب وصل لفين فى الفيديو
        public int WatchedSeconds { get; set; }

        // نسبة المشاهدة
        public decimal WatchedPercentage { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? LastWatchDate { get; set; }
    }
}
