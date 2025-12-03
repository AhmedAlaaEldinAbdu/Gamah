
namespace GradeX.Application.Features.School.TuitionFees.Dto
{
    public class GetAllTuitionFeesRequest
    {
        public Guid SchoolBrancheId { get; set; }
        public string? Search { get; set; }
        public Guid? PaymentMethodId { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    
     }
}
