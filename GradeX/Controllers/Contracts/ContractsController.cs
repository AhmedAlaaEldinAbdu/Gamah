using GradeX.Application.Features.School.Contract.Command.ConfirmContractSign;
using GradeX.Application.Features.School.Contract.Command.Create;
using GradeX.Application.Features.School.Contract.Command.RequestContractSign;
using GradeX.Application.Features.School.Contract.Command.Update;
using GradeX.Application.Features.School.Contract.Dto;
using GradeX.Application.Features.School.Contract.Query.GetAll;
using GradeX.Application.Features.School.Contract.Query.GetByStudentId;
using GradeX.Application.Features.School.School.Command.CreateSchool;
using GradeX.Application.Features.School.School.Dtos;
using MediatR;

namespace GradeX.Controllers.Contracts
{
    public class ContractsController(IMediator _mediator) : ControllerBase
    {

        [HttpPost("CreateSchoolContract")]
        public async Task<IActionResult> Create([FromForm] CreateSchoolContractDto dto)
        {
            var command = new CreateSchoolContractCommand(dto);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("UpdateSchoolContract")]
        public async Task<IActionResult> Update([FromForm] UpdateSchoolContractDto dto)
        {
            var command = new UpdateSchoolContractCommand(dto);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetContractByStudent(Guid studentId)
        {
            var result = await _mediator.Send(new GetContractByStudentIdQuery
            {
                StudentId = studentId
            });

            return Ok(result);
        }

        [HttpPost("request-sign")]
        public async Task<IActionResult> RequestSign([FromBody] RequestContractSignCommand command)
            => Ok(await _mediator.Send(command));

        [HttpPost("confirm-sign")]
        public async Task<IActionResult> ConfirmSign([FromBody] ConfirmContractSignCommand command)
            => Ok(await _mediator.Send(command));

        [HttpGet("GetAllContractBySchoolBranchId")]
        public async Task<IActionResult> GetAllBySchoolBranchId([FromQuery] GetAllContractsBySchoolBranchIdQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }   
    }               
}
