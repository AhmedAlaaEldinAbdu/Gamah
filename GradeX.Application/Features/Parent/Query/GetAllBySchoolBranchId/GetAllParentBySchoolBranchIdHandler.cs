

using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Query.GetAllBySchoolBranchId
{
    public class GetAllParentBySchoolBranchIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetAllParentBySchoolBranchIdQuery, ResponseResult<GetAllParentBySchoolBranchIdResponse>>
    {
        public async Task<ResponseResult<GetAllParentBySchoolBranchIdResponse>> Handle(GetAllParentBySchoolBranchIdQuery request, CancellationToken cancellationToken)
        {
            var paginaton = new PaginationResultDto();
            var parents = _unitOfWork.Repository<Domain.Entities.Parents.Parent>()
                .GetAllAsTracking(x=> x.Students.Any(x=> x.SchoolBrancheId == request.SchoolBranchId)
                ,request.PageNumber , request.PageSize ,ref paginaton )
                .Select(x=> new GetAllParentBySchoolBranchIdDto()
                {
                    Id  = x.Id,
                    UserId = x.UserId,
                    FullName = x.User.FullName
                })
                .ToList();
            var response = new GetAllParentBySchoolBranchIdResponse()
            {
                PageSize = paginaton.PageSize,
                PageIndex = paginaton.PageIndex,
                Parents = parents,
                TotalPages = paginaton.TotalPages,
                TotalItems = paginaton.TotalItems,
            };
            return ResponseResult<GetAllParentBySchoolBranchIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
