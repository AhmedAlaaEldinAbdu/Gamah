
using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.School
{
    public class InstallmentPlan : BaseAuditableEntity
    {
        // الخطط للتقسيط
        public Guid? TuitionFeesId { get; set; }
        public virtual TuitionFees? TuitionFees { get; set; }

        public int? InstallmentsCount { get; set; }

        // توزيع الدفعات
        public InstallmentDistributionType? DistributionType { get; set; }
        public virtual ICollection<Installment>? Installments { get; set; } = new HashSet<Installment>(); // النسب والتواريخ لكل دفعه

        public virtual ICollection<StudentApplication>? StudentApplications { get; set; } = new HashSet<StudentApplication>(); // النسب والتواريخ لكل دفعه

        public virtual ICollection<Invoice.Invoice> Invoices { get; set; } = new List<Invoice.Invoice>();  // الفاوتير

    }
}
