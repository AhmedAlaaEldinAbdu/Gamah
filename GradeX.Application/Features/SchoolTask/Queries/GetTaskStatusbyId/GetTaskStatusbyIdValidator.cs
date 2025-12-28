

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetTaskStatusbyIdValidator : AbstractValidator<GetTaskStatusbyIdQuery>
    {
        public GetTaskStatusbyIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("SchoolTask.IdRequired");
        }
    }
}
