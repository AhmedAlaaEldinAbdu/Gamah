

namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoiceNumbers
{
    public class GetAllInvoiceNumbersResponse : PaginationResultDto
    {
        public List<GetAllInvoiceNumbersDto> invoiceNumbersDtos {  get; set; } = new List<GetAllInvoiceNumbersDto>();
    }
    public class GetAllInvoiceNumbersDto
    {
        public Guid InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
