
namespace GradeX.Application.Features.Citys.Commands.Update
{
    public class UpdateCityCommand : IRequest<Ardalis.Result.Result<CityDto>>
    {
        public Guid Id { get; set; }

        public CreateCityDto Dto { get; set; }

    }
}