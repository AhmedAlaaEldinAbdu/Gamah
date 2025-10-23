
namespace GradeX.Application.Features.Citys.Commands.Create
{
    public class CreateCityCommand : IRequest<Ardalis.Result.Result<CityDto>>
    {

        public CreateCityDto Dto { get; set; }


    }
}


