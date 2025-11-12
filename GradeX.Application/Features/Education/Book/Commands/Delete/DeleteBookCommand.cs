

namespace GradeX.Application.Features.Books.Commands.Delete
{
    public class DeleteBookCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}