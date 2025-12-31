
namespace GradeX.Application.Features.TaskStudents.Commands.Delete
{
    public class DeleteTaskStudentValidator : AbstractValidator<DeleteTaskStudentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTaskStudentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("TaskStudent.IdRequired");
        }
    }
}
