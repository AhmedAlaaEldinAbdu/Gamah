

namespace GradeX.Application.Features.TaskCorrections.Queries.GetById
{
    public class GetTaskCorrectionByIdValidator : AbstractValidator<GetTaskCorrectionByIdQuery>
    {
        public GetTaskCorrectionByIdValidator()
        {
            RuleFor(x => x.TaskStudentId)
                .NotEmpty()
                .WithMessage("TaskCorrection.IdRequired");
        }
    }
}
