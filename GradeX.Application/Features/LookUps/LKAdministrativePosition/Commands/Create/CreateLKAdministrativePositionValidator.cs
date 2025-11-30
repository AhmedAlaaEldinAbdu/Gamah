

namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Create
{
    public class CreateLKAdministrativePositionValidator : AbstractValidator<CreateLKAdministrativePositionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLKAdministrativePositionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
