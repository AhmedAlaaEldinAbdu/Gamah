
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.Student.StudentReminder.Dto
{
    public class CreateStudentReminderDto
    {
        public Guid StudentId { get; set; }
        public Guid? SchoolBrancheId { get; set; }
         // بيانات التذكير
        public string Description { get; set; }    // نص التذكير

        // التواريخ
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsPermanent { get; set; }      // تذكير دائم

        // 🔹 المرفقات
        public List<IFormFile>? Attachments { get; set; }
            = new List<IFormFile>();
    }
}
