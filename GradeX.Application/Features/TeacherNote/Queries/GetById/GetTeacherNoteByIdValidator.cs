

namespace GradeX.Application.Features.TeacherNotes.Queries.GetById
{
    public class GetTeacherNoteByIdValidator : AbstractValidator<GetTeacherNoteByIdQuery>
    {
        public GetTeacherNoteByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("TeacherNote.IdRequired");
        }
    }
}
