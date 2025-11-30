
namespace GradeX.Application.Features.LKAdministrativePositions.Commands.Update
{
    public class UpdateLKAdministrativePositionValidator : AbstractValidator<UpdateLKAdministrativePositionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLKAdministrativePositionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}