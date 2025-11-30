
namespace GradeX.Application.Features.LKTeacherLevels.Commands.Delete
{
    public class DeleteLKTeacherLevelValidator : AbstractValidator<DeleteLKTeacherLevelCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKTeacherLevelValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKTeacherLevel.IdRequired");
        }
    }
}
