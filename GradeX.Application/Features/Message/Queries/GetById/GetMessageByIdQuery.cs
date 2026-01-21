
namespace GradeX.Application.Features.Messages.Queries.GetById
{
    public class GetMessageByIdQuery : IRequest<ResponseResult<MessageDto>>
    {
        public Guid Id { get; set; }
    }
}