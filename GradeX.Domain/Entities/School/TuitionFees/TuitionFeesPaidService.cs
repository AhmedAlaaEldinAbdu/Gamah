

using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.School
{
    //الخدمات والأنشطة المدفوعة
    public class TuitionFeesPaidService : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string? NameEn { get; set; }

        public decimal Amount { get; set; }

        public Guid TuitionFeesId { get; set; }
        public virtual TuitionFees TuitionFees { get; set; }
        public virtual ICollection<StudentApplicationPaidService> StudentAspplicationPaidService { get; set; } = new HashSet<StudentApplicationPaidService>();

    }
}
