namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Command.UpdateRequestStatus
{
    public class TeacherRequestEarlyLeaveCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
        public RequestStatus Status { get; set; }
    }
}
