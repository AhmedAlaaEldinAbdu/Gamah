
using GradeX.Domain.Entities.Books;

namespace GradeX.Domain.Entities.School
{
    public class Preparation : BaseAuditableEntity
    {
        public int? PreparationNumber { get; set; }
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranche { get; set; }
        // التاريخ
        public DateTime PreparationDate { get; set; }

        // المرحلة التعليمية
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }

        // الصفوف الدراسية (أكتر من صف)
        public virtual ICollection<PreparationClassRoom>? PreparationClassRooms { get; set; }  = new HashSet<PreparationClassRoom>();

        // المادة
        public Guid? MaterialId { get; set; }
        public virtual Material? Material { get; set; }

        // الموضوع
        public string TopicAr { get; set; }
        public string TopicEn { get; set; }

        // المحتوى
        public string ContentAr { get; set; }
        public string ContentEn { get; set; }

        // الكتاب (اختياري)
        public Guid? BookId { get; set; }
        public virtual Book? Book { get; set; }

        // من صفحة إلى صفحة (اختياري)
        public int? FromPage { get; set; }
        public int? ToPage { get; set; }


        // الملفات (اختياري)
        public virtual ICollection<PreparationAttachment> Attachments { get; set; } = new HashSet<PreparationAttachment>();
    }
}
