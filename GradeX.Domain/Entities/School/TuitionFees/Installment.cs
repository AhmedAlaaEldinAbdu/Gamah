

namespace GradeX.Domain.Entities.School
{
    public class Installment : BaseAuditableEntity
    {
        // القسط 
            public DateTime DueDate { get; set; }
            public decimal Percentage { get; set; }

            public Guid InstallmentPlanId { get; set; }
            public virtual InstallmentPlan InstallmentPlan { get; set; }
            public virtual ICollection<Invoice.Invoice> Invoices { get; set; } = new List<Invoice.Invoice>();  // الفاوتير


    }
}
