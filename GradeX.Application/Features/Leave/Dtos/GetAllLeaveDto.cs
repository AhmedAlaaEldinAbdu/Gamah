

public class GetAllLeaveDto : PaginationResultDto
{
    public List<LeaveDto> LeaveDto { get; set; } = new List<LeaveDto>();

}

