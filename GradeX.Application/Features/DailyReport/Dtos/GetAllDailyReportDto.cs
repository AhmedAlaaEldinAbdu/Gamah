

public class GetAllDailyReportDto : PaginationResultDto
{
    public List<DailyReportDto> DailyReportDto { get; set; } = new List<DailyReportDto>();

}

