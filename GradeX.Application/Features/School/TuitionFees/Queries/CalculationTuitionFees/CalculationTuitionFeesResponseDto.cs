namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class CalculationTuitionFeesResponseDto
    {
        public decimal TuitionAmount { get; set; }
        public double BooksTotal { get; set; }
        public decimal PaidServicesTotal { get; set; }

        public decimal SubTotal { get; set; }     // قبل الخصومات
        public decimal DiscountTotal { get; set; }
        public decimal GrandTotal { get; set; }   // بعد الخصومات

        public List<bookAmountDto> Books { get; set; } = new();
        public List<serviceAmountDto> PaidServices { get; set; } = new();
        public List<AppliedOfferDto> AppliedOffers { get; set; } = new();

        public InstallmentPlanCalcDto? InstallmentPlan { get; set; }
    }

    public class serviceAmountDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }
    }

    public class bookAmountDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public double Price { get; set; }
    }
    public class AppliedOfferDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public decimal DiscountAmount { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? FixedAmount { get; set; }
        public int OfferType { get; set; } // لو عندك enum خليها enum
    }

    public class InstallmentPlanCalcDto
    {
        public Guid Id { get; set; }
        public InstallmentDistributionType? DistributionType { get; set; }
        public int InstallmentsCount { get; set; }
        public List<InstallmentCalcItemDto> Installments { get; set; } = new();
    }

    public class InstallmentCalcItemDto
    {
        public DateTime? DueDate { get; set; }
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }
    }
}
