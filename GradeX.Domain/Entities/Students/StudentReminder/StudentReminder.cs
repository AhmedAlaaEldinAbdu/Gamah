
namespace GradeX.Domain.Entities.Students.StudentReminder
{
    public class StudentReminder : BaseAuditableEntity
    {
        // العلاقات
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }

        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
        // بيانات التذكير
        public string DescriptionAr { get; set; }    // نص التذكير
        public string? DescriptionEn { get; set; }    // نص التذكير

        // التواريخ
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsPermanent { get; set; }      // تذكير دائم

        // 🔹 المرفقات
        public virtual ICollection<StudentReminderAttachment> Attachments { get; set; }
            = new HashSet<StudentReminderAttachment>();
    }
}
