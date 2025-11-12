
namespace GradeX.Application.Features.Books.Queries.GetById
{
    public class GetBookByIdQuery : IRequest<ResponseResult<BookDto>>
    {
        public Guid Id { get; set; }
    }
}