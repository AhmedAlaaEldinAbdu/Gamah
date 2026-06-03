namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto
{
    public class GetAllStudentRequestEarlyLeaveDto : PaginationResultDto
    {
        public List<StudentRequestEarlyLeaveDto> RequestEarlyLeaves { get; set; } = new List<StudentRequestEarlyLeaveDto>();
    }
}
