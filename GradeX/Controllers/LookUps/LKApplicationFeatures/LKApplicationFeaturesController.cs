using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.LKApplicationFeatures.Queries;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKApplicationFeatures
{
    public class LKApplicationFeaturesController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllApplicationFeaturesQuery()));
        }
    }
}
