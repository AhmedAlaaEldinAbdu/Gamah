

namespace GradeX.Application.Features.Classrooms.Queries.GetById
{
    public class GetClassroomByIdValidator : AbstractValidator<GetClassroomByIdQuery>
    {
        public GetClassroomByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Classroom.IdRequired");
        }
    }
}
