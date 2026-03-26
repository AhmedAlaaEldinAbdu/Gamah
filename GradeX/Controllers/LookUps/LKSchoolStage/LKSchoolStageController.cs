using GradeX.Application.Features.Education.AcademicSubSystem.Queries.GetAcadimicandstage;
using GradeX.Application.Features.LookUps.LKSchoolStage.Queries;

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
        public async Task<IActionResult> GatAllAcadimicStage()
        {
            var result = await _mediator.Send(new GetAcadimicandstageQuery());

            return Ok(result);
        }
    }
}
