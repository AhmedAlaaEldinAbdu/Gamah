
namespace GradeX.Application.Features.School.Offer.Dtos
{
    public class GetAllOffersRequest
    {
        public Guid SchoolBrancheId { get; set; }
        public string? Search {  get; set; }
        public bool? IsActive {  get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
