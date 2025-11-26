
namespace GradeX.Application.Features.Interviews.Commands.Delete
{
    public class DeleteInterviewValidator : AbstractValidator<DeleteInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Interview.IdRequired");
        }
    }
}
