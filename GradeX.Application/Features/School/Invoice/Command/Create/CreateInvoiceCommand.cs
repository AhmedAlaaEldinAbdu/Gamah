
using GradeX.Application.Common.Response;

namespace GradeX.Application.Features.School.Invoice.Command.Create
{
    public class CreateInvoiceCommand : IRequest<ResponseResult<CreateInvoiceResponse>>
    {
        public CreateInvoiceRequest Request { get; set; }

        public CreateInvoiceCommand(CreateInvoiceRequest request)
        {
            Request = request;
        }
    }
}
