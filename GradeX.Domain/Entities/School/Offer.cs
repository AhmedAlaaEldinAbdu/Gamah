
using GradeX.Domain.Entities.Students;

namespace GradeX.Domain.Entities.School
{
    // الخصومات والعروض
    public class Offer : BaseAuditableEntity
    {
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }
        public string NameAr { get; set; }
        public string? NameEn { get; set; }

        public OfferType OfferType { get; set; }

        // لو النوع قيمة Amount
        public decimal? Amount { get; set; }

        // لو النوع نسبة Percentage
        public decimal? Percentage { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // حالة العرض
        public bool IsActive { get; set; }
        public virtual ICollection<StudentApplicationOffer> StudentApplicationOffers { get; set; } = new HashSet<StudentApplicationOffer>();

    }
}
