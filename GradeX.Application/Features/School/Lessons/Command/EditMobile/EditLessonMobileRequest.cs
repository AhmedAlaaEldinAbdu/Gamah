

using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Domain.Common;
using GradeX.Domain.Entities.School.Lesson;

namespace GradeX.Application.Features.School.Lessons.Command.EditMobile
{
    public class EditLessonMobileRequest
    {
        public Guid? BookId { get; set; }
        // عمل الصف
        public int? ClassworkFromPage { get; set; }
        public int? ClassworkToPage { get; set; }
        public string? ClassworkNote { get; set; }
        // الواجب المنزلي
        public int? HomeworkFromPage { get; set; }
        public int? HomeworkToPage { get; set; }
        public string? HomeworkName { get; set; }

        public string? HomeworkNote { get; set; }
        public string? HomeworkDescriptionAr { get; set; }
        public string? HomeworkDescriptionEn { get; set; }
        // إرسال الواجب
        public bool IsHomeworkForAllStudents { get; set; }

        public virtual ICollection<Guid>? LessonsStudents { get; set; } = new HashSet<Guid>();
       public virtual ICollection<Lessons.Dto.EditLessonsAttachmentDto>? AttachmentDtos { get; set; } = new HashSet<EditLessonsAttachmentDto>();
    }
}


