

using GradeX.Application.Features.School.Preparation.Dto;

namespace GradeX.Application.Features.School.Lessons.Dto
{
    public class LessonPreparationDto
    {
        public Guid Id { get; set; }
        public int? PreparationNumber { get; set; }
        public DateTime PreparationDate { get; set; }
        public string Topic { get; set; }

        // المحتوى
        public string Content { get; set; }

        // الكتاب (اختياري)
        public Guid? BookId { get; set; }
        public  string? BookName { get; set; }

        // من صفحة إلى صفحة (اختياري)
        public int? FromPage { get; set; }
        public int? ToPage { get; set; }


        // الملفات (اختياري)
        public  List<PreparationAttachmentDto> Attachments { get; set; } = new List<PreparationAttachmentDto>();
    }
}
