
namespace GradeX.Application.Features.Books.Queries.GetById
{
    public class GetBookByIdQuery : IRequest<ResponseResult<BookGradeDto>>
    {
        public Guid Id { get; set; }
    }
}