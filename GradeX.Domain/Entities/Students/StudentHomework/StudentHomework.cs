
namespace GradeX.Domain.Entities.Students.StudentHomework
{
    public class StudentHomework : BaseAuditableEntity
    {
        // المدرسة
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
        // الطالب
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        // المادة
        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set; }

        // المرفقات فقط
        public virtual ICollection<StudentHomeworkAttachment> Attachments { get; set; }
                = new HashSet<StudentHomeworkAttachment>();
        

    }
}
