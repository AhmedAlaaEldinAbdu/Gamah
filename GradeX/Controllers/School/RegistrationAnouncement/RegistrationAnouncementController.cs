using GradeX.Application.Features.School.RegistrationAnouncement.Command.Create;
using GradeX.Application.Features.School.RegistrationAnouncement.Command.Delete;
using GradeX.Application.Features.School.RegistrationAnouncement.Command.Update;
using GradeX.Application.Features.School.RegistrationAnouncement.Dto;
using GradeX.Application.Features.School.RegistrationAnouncement.Query.GetAll;
using GradeX.Application.Features.School.RegistrationAnouncement.Query.GetById;

namespace GradeX.Controllers.School.RegistrationAnouncement
{
    public class RegistrationAnouncementController : BaseController
    {

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRegistrationAnouncementDto dto)
        {
            var result = await _mediator.Send(new CreateRegistrationAnouncementCommand(dto));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] RegistrationAnouncementDto dto)
        {
            var result = await _mediator.Send(new UpdateRegistrationAnouncementCommand(dto));
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var result = await _mediator.Send(new DeleteRegistrationAnouncementCommand { Id = Id });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetRegistrationAnouncementByIdQuery { Id = id });
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllRegistrationAnouncementByBranchIdQuery dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(result);
        }
    }
}
