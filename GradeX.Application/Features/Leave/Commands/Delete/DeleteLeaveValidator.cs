
namespace GradeX.Application.Features.Leaves.Commands.Delete
{
    public class DeleteLeaveValidator : AbstractValidator<DeleteLeaveCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLeaveValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Leave.IdRequired");
        }
    }
}
