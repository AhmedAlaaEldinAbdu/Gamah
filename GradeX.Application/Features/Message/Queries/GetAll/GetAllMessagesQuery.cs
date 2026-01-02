
namespace GradeX.Application.Features.Messages.Queries.GetAll
{
    public class GetAllMessagesQuery : IRequest<ResponseResult<GetAllMessageDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}