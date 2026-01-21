

namespace GradeX.Application.Features.TeacherAssignments.Queries.GetById
{
    public class GetTeacherAssignmentByIdValidator : AbstractValidator<GetTeacherAssignmentByIdQuery>
    {
        public GetTeacherAssignmentByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("TeacherAssignment.IdRequired");
        }
    }
}
