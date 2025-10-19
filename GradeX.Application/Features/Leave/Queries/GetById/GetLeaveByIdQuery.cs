
namespace GradeX.Application.Features.Leaves.Queries.GetById
{
    public class GetLeaveByIdQuery : IRequest<Ardalis.Result.Result<LeaveDto>>
    {
        public Guid Id { get; set; }
    }
}