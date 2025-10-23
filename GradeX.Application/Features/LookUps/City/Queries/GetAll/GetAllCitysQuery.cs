
namespace GradeX.Application.Features.Citys.Queries.GetAll
{
    public class GetAllCitysQuery : IRequest<Ardalis.Result.Result<GetAllCityDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? RegionId { get; set; }



    }
}