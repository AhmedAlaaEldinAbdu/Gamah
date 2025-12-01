

namespace GradeX.Domain.Entities.LookUps
{
    public class LKPaymentMethod : BaseLookupEntity
    {
        // طرق الدفع
        public bool IsSeed { get; set; }

        public virtual ICollection<TuitionFeesPaymentMethod> TuitionFeesPaymentMethods { get; set; }  = new HashSet<TuitionFeesPaymentMethod>();
    }
}
