using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.Dtos;
using GradeX.Application.Features.LookUps.LKFacalities.Queries;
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
    }
}
