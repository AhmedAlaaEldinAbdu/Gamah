
namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Update
{
    public class UpdateRegistrationAdvertisementCommand : IRequest<ResponseResult<RegistrationAdvertisementDto>>
    {
        public Guid Id { get; set; }

        public CreateRegistrationAdvertisementDto Dto { get; set; }

    }
}