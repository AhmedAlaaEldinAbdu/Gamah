
namespace GradeX.Application.Features.Classrooms.Commands.Delete
{
    public class DeleteClassroomValidator : AbstractValidator<DeleteClassroomCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteClassroomValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Classroom.IdRequired");
        }
    }
}
