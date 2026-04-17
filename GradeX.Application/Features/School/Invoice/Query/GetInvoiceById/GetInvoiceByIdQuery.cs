

namespace GradeX.Application.Features.School.Invoice.Query.GetInvoiceById
{
    public class GetInvoiceByIdQuery : IRequest<ResponseResult<GetInvoiceByIdResponse>>
    {
        public Guid Id { get; set; }
        public string? Language { get; set; } = "ar";
        public GetInvoiceByIdQuery(Guid id, string? language)
        {
            Id = id;
            Language = language;
        }
    }
   
}
