
namespace GradeX.Application.Features.Leaves.Commands.Update
{
    public class UpdateLeaveValidator : AbstractValidator<UpdateLeaveCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLeaveValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}