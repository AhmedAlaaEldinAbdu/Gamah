

namespace GradeX.Application.Features.Students.Queries.GetById
{
    public class GetStudentByIdValidator : AbstractValidator<GetStudentByIdQuery>
    {
        public GetStudentByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Student.IdRequired");
        }
    }
}
