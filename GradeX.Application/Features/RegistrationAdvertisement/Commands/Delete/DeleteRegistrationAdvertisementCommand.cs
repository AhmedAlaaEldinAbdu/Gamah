

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Delete
{
    public class DeleteRegistrationAdvertisementCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}