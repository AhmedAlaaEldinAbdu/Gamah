

namespace GradeX.Application.Features.SchoolTasks.Queries.GetById
{
    public class GetSchoolTaskByIdTeacherValidator : AbstractValidator<GetSchoolTaskByIdTeacherQuery>
    {
        public GetSchoolTaskByIdTeacherValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("SchoolTask.IdRequired");
        }
    }
}
