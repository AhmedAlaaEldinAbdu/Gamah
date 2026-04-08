

namespace GradeX.Application.Features.School.Invoice.Query.GetAllInvoiceNumbers
{
    public class GetAllInvoiceNumbersQuery : IRequest<ResponseResult<GetAllInvoiceNumbersResponse>>
    {
        public GetAllInvoiceNumbersRequest Request { get; set; }

        public GetAllInvoiceNumbersQuery(GetAllInvoiceNumbersRequest request)
        {
            Request = request;
        }
    }
}
