
using GradeX.Application.Features.School.Invoice.Command.Create;
using GradeX.Application.Features.School.Invoice.Command.Delete;
using GradeX.Application.Features.School.Invoice.Query.GetAllInvoiceNumbers;
using GradeX.Application.Features.School.Invoice.Query.GetAllInvoices;
using GradeX.Application.Features.School.Invoice.Query.GetInvoiceById;
using GradeX.Application.Features.School.Invoice.Query.GetItemsByStudentId;
using GradeX.Application.Features.School.TuitionFees.Command.Delete;
using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Features.School.TuitionFees.Queries.GetAll;


namespace GradeX.Controllers.School
{

    public class InvoiceController : BaseController
    {
        /// <summary>
        /// ?? Create 
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInvoiceRequest dto)
        {
            var result = await _mediator.Send(new CreateInvoiceCommand(dto));
            return Ok(result);
        }
        /// <summary>
        /// ?? Get all  with pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(Guid schoolBranchId, [FromQuery] GetAllInvoicesRequest Query)
        {
            var result = await _mediator.Send(new GetAllInvoicesQuery(schoolBranchId,Query));

            return Ok(result);
        }

        /// <summary>
        /// ?? Get 
        /// </summary>
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(new GetInvoiceByIdQuery(Id));
            return Ok(result);
        }

        /// <summary>
        /// ?? Get all  Numbers
        /// </summary>
        [HttpGet("InvoiceNumbers")]
        public async Task<IActionResult> GetAllInvoiceNumbers([FromQuery] GetAllInvoiceNumbersRequest dto)
        {
            var result = await _mediator.Send(new GetAllInvoiceNumbersQuery(dto));

            return Ok(result);
        }

        /// <summary>
        /// ?? Delete  by ID
        /// </summary>
        [HttpDelete("{invoiceId:guid}")]
        public async Task<IActionResult> Delete(Guid invoiceId)
        {
            var result = await _mediator.Send(new DeleteInvoiceCommand(invoiceId));
            return Ok(result);
        }

        /// <summary>
        /// ?? Get all  items
        /// </summary>
        [HttpGet("Items/{studentId: guid}")]
        public async Task<IActionResult> GetItemsByStudentId(Guid studentId , int pageSize , int pageIndex)
        {
            var result = await _mediator.Send(new GetItemsByStudentIdQuery(new GetItemsByStudentIdRequest() { PageSize = pageSize ,PageNumber = pageIndex ,StudentId = studentId }));

            return Ok(result);
        }
    }
}
