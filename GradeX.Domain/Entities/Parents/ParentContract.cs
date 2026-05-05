namespace GradeX.Domain.Entities.Parents
{
    public class ParentContract : BaseAuditableEntity
    {
        public Guid ParentId { get; set; }
        public virtual Parent Parent { get; set; }

        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }

        public bool IsSigned { get; set; } = false; //هل تم توقيع العقد
        public DateTime? SignedAt { get; set; } //تاريخ توقيع العقد
        public string? ContractPdfUrl { get; set; }  //رابط ملف العقد بعد التوقيع
        public string? ContractNumber { get; set; }  //رقم العقد بعد التوقيع
    }
}