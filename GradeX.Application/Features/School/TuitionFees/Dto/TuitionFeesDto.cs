
namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class TuitionFeesDto
    {
        public Guid Id { get; set; }
        public Guid SchoolBrancheId { get; set; }

        // المصروفات الدراسية الأساسية
        public decimal TuitionAmount { get; set; }
        public Guid? LKSchoolStageId { get; set; }
        public string? LkSchoolStageNameAr { get; set; }
        public string? LkSchoolStageNameEn { get; set; }

        // خطط التقسيط
        public List<InstallmentPlanDto>? InstallmentPlansDto { get; set; } = new List<InstallmentPlanDto>();

        // Services & Activities Relations
        public List<TuitionFeesServiceDto>? TuitionFeesServicesDto { get; set; } = new List<TuitionFeesServiceDto>();
        public List<TuitionFeesPaidServiceDto>? TuitionFeesPaidServicesDto { get; set; } = new List<TuitionFeesPaidServiceDto>();

        // طرق الدقع 
        public List<TuitionFeesPaymentMethodDto>? PaymentMethodIds { get; set; } = new List<TuitionFeesPaymentMethodDto>();
    }
}
