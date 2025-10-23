
namespace GradeX.Application.Features.Regions.Queries.GetById
{
    public class GetRegionByIdQuery : IRequest<Ardalis.Result.Result<RegionDto>>
    {
        public Guid Id { get; set; }
    }
}