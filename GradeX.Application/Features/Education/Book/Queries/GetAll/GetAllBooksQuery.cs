
namespace GradeX.Application.Features.Books.Queries.GetAll
{
    public class GetAllBooksQuery : IRequest<ResponseResult<GetAllBookDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}