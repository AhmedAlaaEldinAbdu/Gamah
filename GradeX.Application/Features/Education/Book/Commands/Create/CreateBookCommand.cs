
namespace GradeX.Application.Features.Books.Commands.Create
{
    public class CreateBookCommand : IRequest<ResponseResult<BookGradeDto>>
    {
        public CreateBookDto Dto { get; set; }
    }
}


