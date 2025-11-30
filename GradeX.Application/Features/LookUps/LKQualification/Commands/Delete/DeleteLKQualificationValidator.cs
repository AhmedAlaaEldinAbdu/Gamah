
namespace GradeX.Application.Features.LKQualifications.Commands.Delete
{
    public class DeleteLKLevelsValidator : AbstractValidator<DeleteLKQualificationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKLevelsValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKQualification.IdRequired");
        }
    }
}
