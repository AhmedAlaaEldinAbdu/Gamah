using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.School.Invoice
{
    public class Invoice : BaseAuditableEntity
    {
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public Guid? CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }

        public Guid SchoolBranchId { get; set; }
        public virtual SchoolBranches SchoolBranch { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime InvoiceDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal? TotalDiscount { get; set; }

        public decimal NetAmount { get; set; }

        public decimal? TaxPercentage { get; set; }

        public InvoicePaymentType PaymentType { get; set; }

        public Guid? InstallmentPlanId { get; set; }
        public virtual InstallmentPlan? InstallmentPlan { get; set; }

        public Guid? InstallmentId { get; set; }
        public virtual Installment? Installment { get; set; }

        public virtual ICollection<InvoiceItem> Items { get; set; } = new HashSet<InvoiceItem>();

        public Guid PaymentMethodId { get; set; }
        public virtual LKPaymentMethod PaymentMethod { get; set; }

        public Guid? GradeId { get; set; }
        public virtual Grade? Grade { get; set; }

        public InvoiceStatus Status { get; set; } // Draft , Paid , Cancelled

        public string? ReceiptUrl { get; set; }


        // 🔹 🔥 الجديد 👇

        // كل عمليات الدفع الخاصة بالفاتورة
        public virtual ICollection<InvoicePayment> Payments { get; set; } = new HashSet<InvoicePayment>();

        // إجمالي المدفوع (محسوب)
        public decimal? PaidAmount => Payments.Sum(x => x.Amount);

        // المستحق (محسوب)
        public decimal? DueAmount => NetAmount - PaidAmount;
        public DateTime? DueDate { get; set; } // تاريخ الاستحقاق


        // حالة الدفع الذكية (اختياري)
        public bool IsFullyPaid => DueAmount <= 0;
    }
}