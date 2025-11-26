
namespace GradeX.Application.Features.LKQualifications.Commands.Delete
{
    public class DeleteLKQualificationValidator : AbstractValidator<DeleteLKQualificationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLKQualificationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("LKQualification.IdRequired");
        }
    }
}
