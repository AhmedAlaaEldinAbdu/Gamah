
namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Create
{
    public class CreateRegistrationAdvertisementCommand : IRequest<ResponseResult<RegistrationAdvertisementDto>>
    {

        public CreateRegistrationAdvertisementDto Dto { get; set; }


    }
}


