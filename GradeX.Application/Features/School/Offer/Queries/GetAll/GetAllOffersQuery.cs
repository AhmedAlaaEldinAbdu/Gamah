

using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Queries.GetAll
{
    public class GetAllOffersQuery : IRequest<ResponseResult<GetAllOffersDto>>
    {
        public GetAllOffersRequest Request { get; set; }

        public GetAllOffersQuery(GetAllOffersRequest request)
        {
            Request = request;
        }
    }
}
