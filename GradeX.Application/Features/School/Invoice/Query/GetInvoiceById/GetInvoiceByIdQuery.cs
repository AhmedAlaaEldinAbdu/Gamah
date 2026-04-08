

namespace GradeX.Application.Features.School.Invoice.Query.GetInvoiceById
{
    public class GetInvoiceByIdQuery : IRequest<ResponseResult<GetInvoiceByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetInvoiceByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
