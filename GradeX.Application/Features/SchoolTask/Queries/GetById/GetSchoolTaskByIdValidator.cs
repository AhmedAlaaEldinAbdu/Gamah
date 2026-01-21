

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdValidator : AbstractValidator<GetSchoolTaskByIdQuery>
    {
        public GetSchoolTaskByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("SchoolTask.IdRequired");
        }
    }
}
