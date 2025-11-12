
namespace GradeX.Application.Features.Books.Commands.Update
{
    public class UpdateBookCommand : IRequest<ResponseResult<BookDto>>
    {
        public Guid Id { get; set; }

        public CreateBookDto Dto { get; set; }

    }
}