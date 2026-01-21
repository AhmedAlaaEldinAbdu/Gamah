using GradeX.Api.Controllers;
using GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcadimicandstage;
using GradeX.Application.Features.LookUps.LKSchoolStage.Queries;
using GradeX.Application.Features.Parent.Query.GetById;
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

        [HttpGet("GatAllAcadimicStage")]
        public async Task<IActionResult> GatAllAcadimicStage([FromQuery] string lang = "ar")
        {
            var result = await _mediator.Send(new GetAcadimicandstageQuery
            {
                Language = lang.ToLower()
            });

            return Ok(result);
        }
    }
}
