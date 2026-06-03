using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Delete;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetAll;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById;

namespace GradeX.Controllers.Students
{
    public class StudentRequestEarlyLeaveController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllStudentRequestEarlyLeaveQuery Query)
        {
            var result = await _mediator.Send(Query);

            return Ok(result);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            var result = await _mediator.Send(
                new GetStudentRequestEarlyLeaveByIdQuery { Id = Id }
            );

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] CreateStudentRequestLeaveDto dto)
        {
            var result = await _mediator.Send(new PostStudentRequestLeaveCommand(dto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromForm] PutStudentRequestEarlyLeaveCommand dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromForm] StudentDeleteRequestEarlyLeaveCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
