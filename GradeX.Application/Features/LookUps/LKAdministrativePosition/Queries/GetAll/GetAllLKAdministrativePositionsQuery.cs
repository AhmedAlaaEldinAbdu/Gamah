
namespace GradeX.Application.Features.LKAdministrativePositions.Queries.GetAll
{
    public class GetAllLKAdministrativePositionsQuery : IRequest<ResponseResult<GetAllLKAdministrativePositionDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}