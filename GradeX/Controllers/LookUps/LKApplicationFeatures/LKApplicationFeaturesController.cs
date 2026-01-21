using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.LKApplicationFeatures.Dtos;
using GradeX.Application.Features.LookUps.LKApplicationFeatures.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKApplicationFeatures
{
    public class LKApplicationFeaturesController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLKApplicationFeatuersDto Dto)
        {
            return Ok(await _mediator.Send(Dto));
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllApplicationFeaturesQuery()));
        }
    }
}
