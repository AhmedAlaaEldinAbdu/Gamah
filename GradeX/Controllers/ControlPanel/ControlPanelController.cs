using GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics;

namespace GradeX.Controllers.ControlPanel
{
    public class ControlPanelController : BaseController
    {
        [HttpGet("dashboard-metrics")]
        public async Task<IActionResult> GetSchoolDashboardMetrics([FromQuery] getSchoolDashboardMetricsQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
