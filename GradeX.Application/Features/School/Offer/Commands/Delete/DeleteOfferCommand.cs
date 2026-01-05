

namespace GradeX.Application.Features.Offers.Commands.Delete
{
    public class DeleteOfferCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}