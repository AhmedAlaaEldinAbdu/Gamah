using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Domain.Entities.School.Invoice
{
    public class Invoice : BaseAuditableEntity
    {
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

        // المستحق (محسوب)
        public DateTime? DueDate { get; set; } // تاريخ الاستحقاق

        public virtual ICollection<SchoolContract> SchoolContracts { get; set; } = new HashSet<SchoolContract>();
    }
}