
namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Create
{
    public class CreateLKAdministrativePositionCommand : IRequest<ResponseResult<LKAdministrativePositionDto>>
    {

        public CreateLKAdministrativePositionDto Dto { get; set; }


    }
}


