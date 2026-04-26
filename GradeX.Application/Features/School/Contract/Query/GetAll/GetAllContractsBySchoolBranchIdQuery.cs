using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Query.GetAll
{
    // Query
    public record GetAllContractsBySchoolBranchIdQuery(
        Guid SchoolBranchId,
        int PageNumber,
        int PageSize)
        : IRequest<ResponseResult<ContractListItemDto>>;


}
