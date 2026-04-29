

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetTaskStatusbyIdTeacherValidator : AbstractValidator<GetTaskStatusbyIdTeacherQuery>
    {
        public GetTaskStatusbyIdTeacherValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("SchoolTask.IdRequired");
        }
    }
}
