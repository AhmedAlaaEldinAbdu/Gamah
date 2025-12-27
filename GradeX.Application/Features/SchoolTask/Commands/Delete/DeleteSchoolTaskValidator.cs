
namespace GradeX.Application.Features.SchoolTasks.Commands.Delete
{
    public class DeleteSchoolTaskValidator : AbstractValidator<DeleteSchoolTaskCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSchoolTaskValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("SchoolTask.IdRequired");
        }
    }
}
