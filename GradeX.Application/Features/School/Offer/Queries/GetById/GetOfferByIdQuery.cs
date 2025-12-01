

using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Queries.GetById
{
    public class GetOfferByIdQuery : IRequest<ResponseResult<OfferDto>>
    {
        public Guid Id { get; set; }

        public GetOfferByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
