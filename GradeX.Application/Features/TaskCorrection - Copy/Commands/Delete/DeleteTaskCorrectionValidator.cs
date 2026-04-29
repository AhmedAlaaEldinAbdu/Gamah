
namespace GradeX.Application.Features.TaskCorrections.Commands.Delete
{
    public class DeleteTaskCorrectionTeacherValidator : AbstractValidator<DeleteTaskCorrectionTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTaskCorrectionTeacherValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("TaskCorrection.IdRequired");
        }
    }
}
