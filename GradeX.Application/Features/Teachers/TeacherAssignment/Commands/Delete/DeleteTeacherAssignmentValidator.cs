
namespace GradeX.Application.Features.TeacherAssignments.Commands.Delete
{
    public class DeleteTeacherAssignmentValidator : AbstractValidator<DeleteTeacherAssignmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer _localizer;

        public DeleteTeacherAssignmentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage(_localizer["TeacherAssignmentIdRequired"]);
        }
    }
}
