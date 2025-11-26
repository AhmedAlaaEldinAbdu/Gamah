
namespace GradeX.Application.Features.LKQualifications.Commands.Update
{
    public class UpdateLKQualificationValidator : AbstractValidator<UpdateLKQualificationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLKQualificationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}