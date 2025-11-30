
namespace GradeX.Application.Features.LKLevels.Queries.GetAll
{
    public class GetAllLKLevelsQuery : IRequest<ResponseResult<GetAllLKLevelsDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}