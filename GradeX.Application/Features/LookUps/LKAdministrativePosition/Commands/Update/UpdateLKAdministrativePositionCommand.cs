
namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Update
{
    public class UpdateLKAdministrativePositionCommand : IRequest<ResponseResult<LKAdministrativePositionDto>>
    {
        public Guid Id { get; set; }

        public CreateLKAdministrativePositionDto Dto { get; set; }

    }
}