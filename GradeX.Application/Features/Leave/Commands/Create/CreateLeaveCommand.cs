
namespace GradeX.Application.Features.Leaves.Commands.Create
{
    public class CreateLeaveCommand : IRequest<Ardalis.Result.Result<LeaveDto>>
    {

        public CreateLeaveDto Dto { get; set; }


    }
}


