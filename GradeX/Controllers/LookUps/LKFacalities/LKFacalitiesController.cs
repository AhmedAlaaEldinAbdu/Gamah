using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.Dtos;
using GradeX.Application.Features.LookUps.LKFacalities.Queries;
using GradeX.Application.Features.LookUps.LKFacalities.Queries.GetByIdMobile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKFacalities
{
    public class LKFacalitiesController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLKFacilitiesDto Dto)
        {
            return Ok(await _mediator.Send(Dto));
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLKFacilitiesQuery()));
        }

        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetByIdMobile(Guid Id , [FromQuery] string lang = "ar")
        {
            return Ok(await _mediator.Send(new GetLKFacilityByIdMobileQuery() { Id  =Id , Language = lang}));
        }
    }
}
