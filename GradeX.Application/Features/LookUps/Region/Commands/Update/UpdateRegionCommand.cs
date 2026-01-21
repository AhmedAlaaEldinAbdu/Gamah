
namespace GradeX.Application.Features.Regions.Commands.Update
{
    public class UpdateRegionCommand : IRequest<Ardalis.Result.Result<RegionDto>>
    {
        public Guid Id { get; set; }

        public CreateRegionDto Dto { get; set; }

    }
}