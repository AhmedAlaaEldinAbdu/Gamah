
namespace GradeX.Application.Features.School.Offer.Dtos
{
    public class GetAllOffersDto : PaginationResultDto
    {
        public List<OfferDto> Offers { get; set; } = new List<OfferDto>();
    }
}
