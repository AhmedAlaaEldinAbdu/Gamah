
namespace GradeX.Application.Features.LKTeacherLevels.Commands.Update
{
    public class UpdateLKTeacherLevelValidator : AbstractValidator<UpdateLKTeacherLevelCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLKTeacherLevelValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}