

using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKPaymentMethod : BaseLookupEntity
    {
        // طرق الدفع
        public bool IsSeed { get; set; }
        public virtual ICollection<StudentApplication>? StudentApplications { get; set; } = new HashSet<StudentApplication>(); // النسب والتواريخ لكل دفعه

        public virtual ICollection<TuitionFeesPaymentMethod> TuitionFeesPaymentMethods { get; set; }  = new HashSet<TuitionFeesPaymentMethod>();
    }
}
