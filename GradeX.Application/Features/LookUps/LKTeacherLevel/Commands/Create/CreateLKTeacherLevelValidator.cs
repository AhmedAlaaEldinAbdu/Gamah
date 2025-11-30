

namespace GradeX.Application.Features.LKTeacherLevels.Commands.Create
{
    public class CreateLKTeacherLevelValidator : AbstractValidator<CreateLKTeacherLevelCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKTeacherLevelValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
