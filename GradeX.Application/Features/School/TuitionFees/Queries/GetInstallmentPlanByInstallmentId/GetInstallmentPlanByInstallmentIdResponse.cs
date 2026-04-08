
namespace GradeX.Application.Features.School.TuitionFees.Queries.GetInstallmentPlanByInstallmentId
{
    public class GetInstallmentPlanByInstallmentIdResponse
    {
        public Guid Id  { get; set; }
        public int? InstallmentsCount { get; set; }

        // توزيع الدفعات
        public InstallmentDistributionType? DistributionType { get; set; }
    }
}
