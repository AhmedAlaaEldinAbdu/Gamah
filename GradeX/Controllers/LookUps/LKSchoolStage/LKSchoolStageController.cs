using GradeX.Api.Controllers;
using GradeX.Application.Features.LookUps.LKSchoolStage.Queries;
using Microsoft.AspNetCore.Mvc;

namespace GradeX.Controllers.LookUps.LKSchoolStage
{
    public class LKSchoolStageController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLKSchoolStagesQuery()));
        }
    }
}
