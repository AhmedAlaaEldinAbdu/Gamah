
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class InstallmentPlanDto
    {
        public Guid id { get; set; }
        // الخطه للتقسيط
        public int InstallmentsCount { get; set; }  // عدد الدفعات

        // توزيع الدفعات
        public InstallmentDistributionType? DistributionType { get; set; } // نسب الاستحقاق

        public  List<InstallmentDto>? InstallmentDto { get; set; } 
    }
}
