
namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoiceNumbers
{
    public class GetAllInvoiceNumbersRequest
    { 
        public Guid SchoolBranchId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
