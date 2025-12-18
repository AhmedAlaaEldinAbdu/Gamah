
namespace GradeX.Application.Features.StudentApplications.Commands.Delete
{
    public class DeleteStudentApplicationValidator : AbstractValidator<DeleteStudentApplicationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteStudentApplicationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("StudentApplication.IdRequired");
        }
    }
}
