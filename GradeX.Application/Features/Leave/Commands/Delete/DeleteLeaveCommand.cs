

namespace GradeX.Application.Features.Leaves.Commands.Delete
{
    public class DeleteLeaveCommand : IRequest<Ardalis.Result.Result<Guid>>
    {
        public Guid Id { get; set; }
    }
}