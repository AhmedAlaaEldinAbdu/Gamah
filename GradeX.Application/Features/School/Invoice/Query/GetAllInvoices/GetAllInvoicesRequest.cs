
namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoices
{
    public class GetAllInvoicesRequest
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public string? Search {  get; set; }
        public Guid? PaymentMethodId { get; set; }
        public Guid? GradeId { get; set; }
        public Guid? CustomerId { get; set; }
        public string Language { get; set; } = "ar";


    }
}
