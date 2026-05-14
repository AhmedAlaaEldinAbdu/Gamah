
using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Query.GetAllBySchoolBranchId
{
    public class GetAllParentBySchoolBranchIdQuery : IRequest<ResponseResult<GetAllParentBySchoolBranchIdResponse>>
    {
        public Guid? SchoolBranchId { get; set; }
        public int PageSize { get; set; } = 10;
        public int PageNumber { get; set; } = 1;
    }
}
