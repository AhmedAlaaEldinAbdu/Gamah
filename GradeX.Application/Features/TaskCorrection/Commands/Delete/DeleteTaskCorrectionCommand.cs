

namespace GradeX.Application.Features.TaskCorrections.Commands.Delete
{
    public class DeleteTaskCorrectionCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}