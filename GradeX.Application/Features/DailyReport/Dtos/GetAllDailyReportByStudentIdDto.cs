namespace GradeX.Application.Features.DailyReport.Dtos
{
    public class GetAllDailyReportByStudentIdDto : PaginationResultDto
    {
        public List<DailyReportByStudentIdDto> DailyReportByStudentIdDto { get; set; } = new List<DailyReportByStudentIdDto>();
    }
}
