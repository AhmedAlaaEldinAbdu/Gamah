

namespace GradeX.Application.Features.LKQualifications.Commands.Create
{
    public class CreateLKQualificationValidator : AbstractValidator<CreateLKQualificationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKQualificationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
