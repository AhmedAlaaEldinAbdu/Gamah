using GradeX.Api.Controllers;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.School.Command.UpdateSchool;
using GradeX.Application.Features.School.School.Dtos;
using Microsoft.AspNetCore.Http;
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

    }
}
