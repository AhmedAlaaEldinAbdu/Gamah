

namespace GradeX.Application.Features.TaskCorrections.Queries.GetById
{
    public class GetTaskCorrectionByIdTeacherValidator : AbstractValidator<GetTaskCorrectionByIdTeacherQuery>
    {
        public GetTaskCorrectionByIdTeacherValidator()
        {
            RuleFor(x => x.TaskStudentId)
                .NotEmpty()
                .WithMessage("TaskCorrection.IdRequired");
        }
    }
}
