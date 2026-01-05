
namespace GradeX.Application.Features.Offers.Queries.GetById
{
    public class GetOfferByIdQuery : IRequest<ResponseResult<OfferDto>>
    {
        public Guid Id { get; set; }
    }
}