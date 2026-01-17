
namespace GradeX.Application.Features.StudentDelegation.Command.Delete
{
    public class DeleteStudentDelegationCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }

        public DeleteStudentDelegationCommand(Guid id)
        {
            Id = id;
        }
    }
}
