
namespace GradeX.Application.Features.TeacherMessages.Commands.Delete
{
    public class DeleteTeacherMessageValidator : AbstractValidator<DeleteTeacherMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeacherMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("TeacherMessage.IdRequired");
        }
    }
}
