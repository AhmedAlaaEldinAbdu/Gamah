
namespace GradeX.Application.Features.SchoolTasks.Commands.Delete
{
    public class DeleteSchoolTaskTeacherValidator : AbstractValidator<DeleteSchoolTaskTeacherCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSchoolTaskTeacherValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("SchoolTask.IdRequired");
        }
    }
}
