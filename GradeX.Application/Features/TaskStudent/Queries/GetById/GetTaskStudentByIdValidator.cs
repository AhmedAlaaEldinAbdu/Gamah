

namespace GradeX.Application.Features.TaskStudents.Queries.GetById
{
    public class GetTaskStudentByIdValidator : AbstractValidator<GetTaskStudentByIdQuery>
    {
        public GetTaskStudentByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("TaskStudent.IdRequired");
        }
    }
}
