
namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class TuitionFeesOfferDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }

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
