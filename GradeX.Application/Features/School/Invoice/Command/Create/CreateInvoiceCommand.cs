
using GradeX.Application.Common.Response;
using GradeX.Application.Features.School.Invoice.Query.GetInvoiceById;

namespace GradeX.Application.Features.School.Invoice.Command.Create
{
    public class CreateInvoiceCommand : IRequest<ResponseResult<GetInvoiceByIdResponse>>
    {
        public CreateInvoiceRequest Request { get; set; }

        public CreateInvoiceCommand(CreateInvoiceRequest request)
        {
            Request = request;
        }
    }
}
