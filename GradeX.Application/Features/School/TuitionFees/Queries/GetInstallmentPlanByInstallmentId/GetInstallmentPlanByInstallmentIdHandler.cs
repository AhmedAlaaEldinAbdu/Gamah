


namespace GradeX.Application.Features.School.TuitionFees.Queries.GetInstallmentPlanByInstallmentId
{
    public class GetInstallmentPlanByInstallmentIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetInstallmentPlanByInstallmentIdQuery, ResponseResult<GetInstallmentPlanByInstallmentIdResponse>>
    {
        public async Task<ResponseResult<GetInstallmentPlanByInstallmentIdResponse>> Handle(GetInstallmentPlanByInstallmentIdQuery request, CancellationToken cancellationToken)
        {
            var installmentPlan = _unitOfWork.Repository<Domain.Entities.School.InstallmentPlan>().GetAllAsNoTracking(x=> x.Installments.Any(x=> x.Id == request.InstallmentId))
                .Select(x=>new  GetInstallmentPlanByInstallmentIdResponse()
                {
                    Id = x.Id,
                    DistributionType = x.DistributionType,
                    InstallmentsCount = x.InstallmentsCount,
                })
                .FirstOrDefault();

            return ResponseResult<GetInstallmentPlanByInstallmentIdResponse>.Success(installmentPlan, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
