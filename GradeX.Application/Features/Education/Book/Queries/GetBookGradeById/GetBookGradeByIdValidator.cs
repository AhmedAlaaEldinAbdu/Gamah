

namespace GradeX.Application.Features.Books.Queries.GetBookGradeById
{
    public class GetBookGradeByIdValidator : AbstractValidator<GetBookGradeByIdQuery>
    {
        public GetBookGradeByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Book.IdRequired");
        }
    }
}
