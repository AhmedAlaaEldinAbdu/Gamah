

namespace GradeX.Application.Features.ControlPanel.Query.GetAttendanceStatistics
{
    public class GetAttendanceStatisticsQuery :  IRequest<ResponseResult<List<AttendanceStatisticsDto>>>
{
    public Guid SchoolBranchId { get; set; }

    public AttendanceFilterType FilterType { get; set; }
}
    public enum AttendanceFilterType
    {
        Day = 1,
        Week = 2,
        Month = 3,
        Term = 4
    }


}
