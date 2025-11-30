
namespace GradeX.Application.Features.LKAdministrativePositions.Queries.GetById
{
    public class GetLKAdministrativePositionByIdQuery : IRequest<ResponseResult<LKAdministrativePositionDto>>
    {
        public Guid Id { get; set; }
    }
}