
namespace GradeX.Application.Features.Regions.Commands.Create
{
    public class CreateRegionCommand : IRequest<Ardalis.Result.Result<RegionDto>>
    {

        public CreateRegionDto Dto { get; set; }


    }
}


