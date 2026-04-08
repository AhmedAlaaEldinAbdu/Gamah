

namespace GradeX.Domain.Entities.School.Invoice
{
    public class InvoicePayment : BaseAuditableEntity
    {
        // المدفوعات
        public Guid InvoiceId { get; set; }
        public virtual Invoice Invoice { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public Guid PaymentMethodId { get; set; }
        public virtual LKPaymentMethod PaymentMethod { get; set; }
    }
}
