using GradeX.Api.Controllers;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.EditApplicationStatus;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetAll;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.School.ApplicationsJobAdvertisement
{
    public class ApplicationsJobAdvertisementController : BaseController
    {

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateApplicationsJobAdvertisementDto dto)
        {
            var result = await _mediator.Send(new CreateApplicationsJobAdvertisementCommand(dto));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetAllApplicationsJobRequest request)
        {
            var result = await _mediator.Send(new GetAllApplicationsJobAdvertisementQuery(request));
            return Ok(result.Data);
        }


        [HttpPut("EditApplicationStatus")]
        public async Task<IActionResult> EditApplicationStatus([FromBody] EditApplicationStatusRequest dto)
        {
            var result = await _mediator.Send(new EditApplicationStatusCommand(dto));
            return Ok(result);
        }
    }
}
