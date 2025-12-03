

namespace GradeX.Domain.Entities.School
{
    public class TuitionFees : BaseAuditableEntity
    {
        public Guid SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches SchoolBranches { get; set; }

        // المصروفات الدراسية الأساسية
        public decimal TuitionAmount { get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public virtual LKSchoolStage? LKSchoolStage { get; set; }

        // خطط التقسيط
        public virtual ICollection<InstallmentPlan>? InstallmentPlans { get; set; } = new HashSet<InstallmentPlan>();

        // Services & Activities Relations
        public virtual ICollection<TuitionFeesService>? Services { get; set; } = new HashSet<TuitionFeesService>();
        public virtual ICollection<TuitionFeesPaidService>? PaidServices { get; set; } = new HashSet<TuitionFeesPaidService>();

        // طرق الدقع 
        public virtual ICollection<TuitionFeesPaymentMethod> TuitionFeesPaymentMethods { get; set; } = new HashSet<TuitionFeesPaymentMethod>();
    }
}
