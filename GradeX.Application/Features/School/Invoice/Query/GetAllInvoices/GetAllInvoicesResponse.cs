

namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoices
{
    public class GetAllInvoicesResponse : PaginationResultDto
    {
        public List<GetAllInvoicesDto> InvoicesDtos { get; set; } = new List<GetAllInvoicesDto>();
    }
}
