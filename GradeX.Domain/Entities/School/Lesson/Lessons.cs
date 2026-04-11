using GradeX.Domain.Entities.Books;
using GradeX.Domain.Entities.School.Lesson;
using GradeX.Domain.Entities.Teachers;

namespace GradeX.Domain.Entities.School.Lesson
{
    public class Lessons : BaseAuditableEntity
    {
        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set; }
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid? BookId { get; set; }
        public virtual Book Book { get; set; }
        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
        // عمل الصف
        public int? ClassworkFromPage { get; set; }
        public int? ClassworkToPage { get; set; }
        public string? ClassworkNote { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public DateTime? Date {  get; set; }
        public Guid? GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid? ClassroomId { get; set; }
        public virtual Classroom? Classroom { get; set; }
        // الواجب المنزلي
        public int? HomeworkFromPage { get; set; }
        public int? HomeworkToPage { get; set; }
        public string? HomeworkName { get; set; }

        public string? HomeworkNote{ get; set; }
        public string? HomeworkDescriptionAr { get; set; }
        public string? HomeworkDescriptionEn { get; set; }
        // إرسال الواجب
        public bool IsHomeworkForAllStudents { get; set; }
        public virtual ICollection<LessonsStudent> LessonsStudent { get; set; } = new HashSet<LessonsStudent>();
        public virtual ICollection<LessonsAttachment>? Attachments { get; set; } = new HashSet<LessonsAttachment>();
    }
}
