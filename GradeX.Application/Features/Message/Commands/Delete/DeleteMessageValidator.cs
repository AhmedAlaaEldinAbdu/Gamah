
namespace GradeX.Application.Features.Messages.Commands.Delete
{
    public class DeleteMessageValidator : AbstractValidator<DeleteMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Message.IdRequired");
        }
    }
}
