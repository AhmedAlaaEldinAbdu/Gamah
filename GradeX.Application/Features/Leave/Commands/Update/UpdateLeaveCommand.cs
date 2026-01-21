
namespace GradeX.Application.Features.Leaves.Commands.Update
{
    public class UpdateLeaveCommand : IRequest<Ardalis.Result.Result<LeaveDto>>
    {
        public Guid Id { get; set; }

        public CreateLeaveDto Dto { get; set; }

    }
}