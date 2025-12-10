
namespace GradeX.Application.Features.Books.Queries.GetBookGradeById
{
    public class GetBookGradeByIdQuery : IRequest<ResponseResult<BookGradeDto>>
    {
        public Guid Id { get; set; }
    }
}