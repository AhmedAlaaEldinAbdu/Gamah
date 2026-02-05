
namespace GradeX.Application.Features.StudentInterviews.Commands.Delete
{
    public class DeleteStudentInterviewValidator : AbstractValidator<DeleteStudentInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteStudentInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("StudentInterview.IdRequired");
        }
    }
}
