
namespace GradeX.Application.Features.RegistrationAdvertisements.Queries.GetById
{
    public class GetRegistrationAdvertisementByIdQuery : IRequest<ResponseResult<RegistrationAdvertisementDto>>
    {
        public Guid Id { get; set; }
    }
}