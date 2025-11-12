
namespace GradeX.Application.Features.Books.Commands.Create
{
    public class CreateBookCommand : IRequest<ResponseResult<BookDto>>
    {

        public CreateBookDto Dto { get; set; }


    }
}


