

namespace GradeX.Domain.Entities.School.Invoice
{
    public class InvoiceItem : BaseAuditableEntity
    {
        public Guid InvoiceId { get; set; }
        public virtual Invoice Invoice { get; set; }

        public string Name { get; set; } // بند (رسوم دراسية - باص - نشاط)
        public string? NameEn { get; set; } // بند (رسوم دراسية - باص - نشاط)
        public decimal Amount { get; set; }
        //public decimal Discount { get; set; }

        //public decimal Net => Amount - Discount;
    }
}
