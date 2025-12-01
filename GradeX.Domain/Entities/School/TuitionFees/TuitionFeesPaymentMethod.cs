

namespace GradeX.Domain.Entities.School
{
    public class TuitionFeesPaymentMethod : BaseAuditableEntity
    {
        public Guid TuitionFeesId { get; set; }
        public virtual TuitionFees TuitionFees { get; set; }

        public Guid PaymentMethodId { get; set; }
        public virtual LKPaymentMethod PaymentMethod { get; set; }
    }
}
