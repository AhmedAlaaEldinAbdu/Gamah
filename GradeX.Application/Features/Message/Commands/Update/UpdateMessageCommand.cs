
namespace GradeX.Application.Features.Messages.Commands.Update
{
    public class UpdateMessageCommand : CreateMessageDto, IRequest<ResponseResult<MessageDto>>
    {
        public Guid Id { get; set; }


    }
}