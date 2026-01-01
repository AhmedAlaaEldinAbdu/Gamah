
namespace GradeX.Application.Features.Messages.Commands.Create
{
    public class CreateMessageCommand : IRequest<ResponseResult<MessageDto>>
    {

        public CreateMessageDto Dto { get; set; }


    }
}


