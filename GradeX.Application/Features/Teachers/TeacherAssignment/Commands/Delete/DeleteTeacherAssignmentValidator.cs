
namespace GradeX.Application.Features.TeacherAssignments.Commands.Delete
{
    public class DeleteTeacherAssignmentValidator : AbstractValidator<DeleteTeacherAssignmentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeacherAssignmentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("TeacherAssignment.IdRequired");
        }
    }
}
