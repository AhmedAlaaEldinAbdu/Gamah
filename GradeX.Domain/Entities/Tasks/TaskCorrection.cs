namespace GradeX.Domain.Entities.Tasks
{
    public class TaskCorrection : BaseAuditableEntity 
    {
        public Guid TaskStudentId { get; set; }
        public virtual TaskStudent TaskStudent { get; set; }
        public CorrectionType CorrectionType { get; set; }

        // ===== في حالة الدرجات =====
        public decimal? StudentScore { get; set; }   // درجة الطالب
        public decimal? MaxScore { get; set; }       // الدرجة النهائية

        // ===== في حالة التقييم =====
        public EvaluationGrade? EvaluationGrade { get; set; }

        // تعليق المدرس
        public string? Feedback { get; set; }

        public virtual ICollection<TaskCorrectionAttachment> Attachments { get; set; }= new HashSet<TaskCorrectionAttachment>();
    }
}
