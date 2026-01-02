

namespace GradeX.Application.Features.Notes.Queries.GetById
{
    public class GetNoteByIdValidator : AbstractValidator<GetNoteByIdQuery>
    {
        public GetNoteByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Note.IdRequired");
        }
    }
}
