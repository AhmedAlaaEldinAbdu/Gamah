

namespace GradeX.Application.Features.Books.Queries.GetById
{
    public class GetBookByIdValidator : AbstractValidator<GetBookByIdQuery>
    {
        public GetBookByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Book.IdRequired");
        }
    }
}
