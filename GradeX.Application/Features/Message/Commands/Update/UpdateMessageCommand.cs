
namespace GradeX.Application.Features.Messages.Commands.Update
{
    public class UpdateMessageCommand : IRequest<ResponseResult<MessageDto>>
    {
        public Guid Id { get; set; }

        public CreateMessageDto Dto { get; set; }

    }
}