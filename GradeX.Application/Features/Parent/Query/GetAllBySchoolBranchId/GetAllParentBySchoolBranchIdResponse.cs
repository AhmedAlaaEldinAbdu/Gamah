
using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Query.GetAllBySchoolBranchId
{
    public class GetAllParentBySchoolBranchIdResponse : PaginationResultDto
    {
        public List<GetAllParentBySchoolBranchIdDto> Parents { get; set; } = new();
    }
}
