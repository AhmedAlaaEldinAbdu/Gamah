
namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class GetTuitionFeesByGradeIdDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBrancheId { get; set; }

        // المصروفات الدراسية الأساسية
        public decimal TuitionAmount { get; set; }
        public Guid? GradeId { get; set; }
        public string? GradeName { get; set; }

        // خطط التقسيط
        public List<InstallmentPlanDto>? InstallmentPlansDto { get; set; } = new List<InstallmentPlanDto>();

        // Services & Activities Relations
        public List<TuitionFeesServiceByGradeIdDto>? TuitionFeesServicesDto { get; set; } = new List<TuitionFeesServiceByGradeIdDto>();
        public List<TuitionFeesServiceByGradeIdDto>? TuitionFeesPaidServicesDto { get; set; } = new List<TuitionFeesServiceByGradeIdDto>();

        // طرق الدقع 
        public List<PaymentMethodByGradeIdDto>? PaymentMethodIds { get; set; } = new List<PaymentMethodByGradeIdDto>();
        public List<TuitionFeesOfferDto>? Offers { get; set; } = new List<TuitionFeesOfferDto>();
        public List<TuitionFeesBookDto>? Books { get; set; } = new List<TuitionFeesBookDto>();
    }
}
