
namespace GradeX.Application.Features.Books.Commands.Update
{
    public class UpdateBookCommand : IRequest<ResponseResult<BookGradeDto>>
    {
        public Guid Id { get; set; }
        public string FilePath { get; set; }
        public CreateBookDto Dto { get; set; }

    }
}