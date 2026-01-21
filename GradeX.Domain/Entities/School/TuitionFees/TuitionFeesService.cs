
namespace GradeX.Domain.Entities.School
{
    // الخدمات والأنشطة الأساسية التابعة للرسوم الدراسية
    public class TuitionFeesService : BaseAuditableEntity
    {

        public string NameAr { get; set; }
        public string? NameEn { get; set; }

        public Guid TuitionFeesId { get; set; }
        public virtual TuitionFees TuitionFees { get; set; } // الرسوم الدراسيه
    }
}
