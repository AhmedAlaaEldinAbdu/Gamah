

namespace GradeX.Application.Features.LKTeacherLevels.Queries.GetById
{
    public class GetLKTeacherLevelByIdValidator : AbstractValidator<GetLKTeacherLevelByIdQuery>
    {
        public GetLKTeacherLevelByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("LKTeacherLevel.IdRequired");
        }
    }
}
