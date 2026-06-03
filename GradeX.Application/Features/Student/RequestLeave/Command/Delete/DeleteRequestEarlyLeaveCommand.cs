namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Delete
{
    public class StudentDeleteRequestEarlyLeaveCommand : IRequest<ResponseResult<bool>>
    {
        public Guid Id { get; set; }
    }
}
