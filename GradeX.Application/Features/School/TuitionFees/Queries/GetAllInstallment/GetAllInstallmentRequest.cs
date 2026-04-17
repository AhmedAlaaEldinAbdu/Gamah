

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAllInstallment
{
    public class GetAllInstallmentRequest
    {
        public Guid? InstallmentPlanId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
