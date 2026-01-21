
namespace GradeX.Application.Features.TaskCorrections.Commands.Delete
{
    public class DeleteTaskCorrectionValidator : AbstractValidator<DeleteTaskCorrectionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTaskCorrectionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("TaskCorrection.IdRequired");
        }
    }
}
