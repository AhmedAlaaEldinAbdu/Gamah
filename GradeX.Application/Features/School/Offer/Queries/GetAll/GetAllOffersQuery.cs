
namespace GradeX.Application.Features.Offers.Queries.GetAll
{
    public class GetAllOffersQuery : IRequest<ResponseResult<GetAllOfferDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public Guid SchoolBranchId { get; set; }


    }
}