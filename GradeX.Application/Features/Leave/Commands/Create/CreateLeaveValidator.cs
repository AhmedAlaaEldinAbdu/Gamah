

namespace GradeX.Application.Features.Leaves.Commands.Create
{
    public class CreateLeaveValidator : AbstractValidator<CreateLeaveCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateLeaveValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
