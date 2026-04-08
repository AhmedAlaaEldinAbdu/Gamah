using GradeX.Api.Controllers;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Delete;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetAll;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.Teachers
{
    public class TeacherRequestEarlyLeaveController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllRequestEarlyLeaveQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(
                new GetRequestEarlyLeaveByIdQuery { Id = Id }
            );

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] CreateRequestLeaveDto dto)
        {
            var result = await _mediator.Send(new PostRequestLeaveCommand(dto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromForm] PutRequestEarlyLeaveCommand dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromForm] DeleteRequestEarlyLeaveCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
