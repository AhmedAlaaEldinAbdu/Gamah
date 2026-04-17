

namespace GradeX.Application.Features.School.TuitionFees.Queries.GetAllInstallment
{
    public class GetAllInstallmentHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllInstallmentQuery, ResponseResult<GetAllInstallmentResponse>>
    {
        public async Task<ResponseResult<GetAllInstallmentResponse>> Handle(GetAllInstallmentQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var list = _unitOfWork.Repository<Domain.Entities.School.Installment>().GetAllAsTracking(x => 
            x.InstallmentPlan.TuitionFees.SchoolBrancheId == request.SchoolBranchId
            &&(request.Request.InstallmentPlanId == null || x.InstallmentPlanId == request.Request.InstallmentPlanId),
            request.Request.PageNumber, request.Request.PageSize, ref pagination)
                .Select(x => new GetAllInstallmentDto()
                {
                    Id = x.Id,
                    Percentage = x.Percentage,
                    DueDate = x.DueDate,
                })
                .ToList();

            var response = new GetAllInstallmentResponse()
            {
                PageSize = pagination.PageSize,
                PageIndex = pagination.PageIndex,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                GetAllInstallmentDtos = list
            };

            return ResponseResult<GetAllInstallmentResponse>.Success(response, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
