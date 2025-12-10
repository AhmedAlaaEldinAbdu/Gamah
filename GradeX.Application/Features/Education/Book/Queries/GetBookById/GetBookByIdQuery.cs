namespace GradeX.Application.Features.Education.Book.Queries.GetBookById
{
    public class GetBookByIdQuery : IRequest<ResponseResult<BookDto>>
    {
        public Guid Id { get; set; }
    }
}
