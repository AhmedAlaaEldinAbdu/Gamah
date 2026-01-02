
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.StudentHomework.Dto
{
    public class CreateStudentHomeworkDto
    {
        public Guid? SchoolBrancheId { get; set; }
         // الطالب
        public Guid StudentId { get; set; }
        // المادة
        public Guid MaterialId { get; set; }

        // المرفقات فقط
        public  List<IFormFile>? Attachments { get; set; } = new List<IFormFile>();
    }
}
