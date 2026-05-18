using GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics.Dto;

namespace GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics
{
    public class getSchoolDashboardMetricsQuery : IRequest<ResponseResult<getSchoolDashboardMetricsDto>>
    {
        public Guid SchoolBranchId { get; set; }
    }
}
