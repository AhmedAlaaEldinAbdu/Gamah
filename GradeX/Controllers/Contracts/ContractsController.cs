using GradeX.Application.Features.School.Contract.Command.Create;
using GradeX.Application.Features.School.Contract.Query.GetByStudentId;
using MediatR;

namespace GradeX.Controllers.Contracts
{
    public class ContractsController(IMediator _mediator) : ControllerBase
    {

        [HttpPost("CreateSchoolContract")]
        public async Task<IActionResult> Create([FromBody] CreateSchoolContractCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetContractByStudent(Guid studentId)
        {
            var result = await _mediator.Send(new GetContractByStudentIdQuery
            {
                StudentId = studentId
            });

            return Ok(result);
        }
    }
}
