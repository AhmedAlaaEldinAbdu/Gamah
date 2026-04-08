namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Delete
{
    public class DeleteRequestEarlyLeaveCommand : IRequest<TeacherResponseResult<bool>>
    {
        public Guid Id { get; set; }
    }
}
