namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto
{
    public class GetAllRequestEarlyLeaveDto : PaginationResultDto
    {
        public List<RequestEarlyLeaveDto> RequestEarlyLeaves { get; set; } = new List<RequestEarlyLeaveDto>();
    }
}
