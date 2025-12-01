

namespace GradeX.Application.Features.School.Offer.Dtos
{
    public class OfferDto
    {
        public Guid Id { get; set; }
        public Guid? SchoolBrancheId { get; set; }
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
    }
}
