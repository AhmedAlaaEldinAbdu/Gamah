
namespace GradeX.Application.Features.Citys.Queries.GetById
{
    public class GetCityByIdQuery : IRequest<Ardalis.Result.Result<CityDto>>
    {
        public Guid Id { get; set; }
    }
}