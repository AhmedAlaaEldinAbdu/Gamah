
using GradeX.Domain.Enums;

namespace GradeX.Application.Features.Materials.Queries.GetAll
{
    public class GetAllMaterialsQuery : IRequest<ResponseResult<GetAllMaterialDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchName { get; set; }
        public MaterialLevel? Level { get; set; }
        public Guid SchoolBranchId { get; set; }

        public Guid? GradeId { get; set; }
    }
}