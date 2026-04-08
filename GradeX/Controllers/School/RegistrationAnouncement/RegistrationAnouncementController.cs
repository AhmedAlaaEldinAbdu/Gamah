using GradeX.Application.Features.School.RegistrationAnouncement.Command.Create;
using GradeX.Application.Features.School.RegistrationAnouncement.Command.Update;
using GradeX.Application.Features.School.RegistrationAnouncement.Dto;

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
    }
}
