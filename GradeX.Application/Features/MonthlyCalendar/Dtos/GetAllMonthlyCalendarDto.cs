

public class GetAllMonthlyCalendarDto : PaginationResultDto
{
    public List<MonthlyCalendarDto> MonthlyCalendarDto { get; set; } = new List<MonthlyCalendarDto>();

}

