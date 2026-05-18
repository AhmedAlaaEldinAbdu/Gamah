

namespace GradeX.Application.Features.ControlPanel.Query.GetAttendanceStatistics
{
    public class AttendanceStatisticsDto
    {
        public Guid StageId { get; set; }

        public string? StageNameAr { get; set; }
        public string? StageNameEn { get; set; }

        public double AttendancePercentage { get; set; }

        public int PresentCount { get; set; }

        public int TotalCount { get; set; }
        public double ChangePercentage { get; set; }

        public bool IsIncrease { get; set; }
    }
}
