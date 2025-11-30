

namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Delete
{
    public class DeleteLKAdministrativePositionCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}