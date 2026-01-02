

namespace GradeX.Application.Features.Student.StudentReminder.Dto
{
    public class StudentReminderDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid? SchoolBrancheId { get; set; }
         // بيانات التذكير
        public string Description { get; set; }    // نص التذكير

        // التواريخ
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsPermanent { get; set; }      // تذكير دائم

        public DateTime? CreatedOn { get; set; }

        // 🔹 المرفقات
        public List<StudentReminderAttachmentDto> Attachments { get; set; }
            = new List<StudentReminderAttachmentDto>();
    }
}
