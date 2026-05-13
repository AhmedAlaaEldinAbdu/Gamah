namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto
{
    public class GetAllTeacherRequestEarlyLeaveDto : PaginationResultDto
    {
        public List<TeacherRequestEarlyLeaveDto> TeacherRequestsEarlyLeaves { get; set; } = new List<TeacherRequestEarlyLeaveDto>();
    }
}
