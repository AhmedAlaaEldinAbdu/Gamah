
namespace GradeX.Application.Features.School.TuitionFees.Queries.GetInstallmentPlanByInstallmentId
{
    public class GetInstallmentPlanByInstallmentIdQuery : IRequest<ResponseResult<GetInstallmentPlanByInstallmentIdResponse>>
    {
        public Guid InstallmentId { get; set; }

        public GetInstallmentPlanByInstallmentIdQuery(Guid installmentId)
        {
            InstallmentId = installmentId;
        }
    }
}
