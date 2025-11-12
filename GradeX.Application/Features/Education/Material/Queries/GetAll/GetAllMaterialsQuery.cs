
namespace GradeX.Application.Features.Materials.Queries.GetAll
{
    public class GetAllMaterialsQuery : IRequest<ResponseResult<GetAllMaterialDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}