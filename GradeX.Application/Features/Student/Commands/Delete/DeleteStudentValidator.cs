
namespace GradeX.Application.Features.Students.Commands.Delete
{
    public class DeleteStudentValidator : AbstractValidator<DeleteStudentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteStudentValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Student.IdRequired");
        }
    }
}
