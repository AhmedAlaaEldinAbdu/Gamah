
namespace GradeX.Application.Features.Regions.Queries.GetAll
{
    public class GetAllRegionsQuery : IRequest<Ardalis.Result.Result<GetAllRegionDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid? CountryId { get; set; }


    }
}