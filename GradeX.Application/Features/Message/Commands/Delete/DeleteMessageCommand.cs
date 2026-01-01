

namespace GradeX.Application.Features.Messages.Commands.Delete
{
    public class DeleteMessageCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}