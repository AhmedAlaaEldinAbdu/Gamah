

namespace GradeX.Application.Features.School.Invoice.Command.Delete
{
    public class DeleteInvoiceCommand : IRequest<ResponseResult<DeleteInvoiceResponse>>
    {
        public Guid InvoiceId { get; set; }

        public DeleteInvoiceCommand(Guid invoiceId)
        {
            InvoiceId = invoiceId;
        }
    }
}
