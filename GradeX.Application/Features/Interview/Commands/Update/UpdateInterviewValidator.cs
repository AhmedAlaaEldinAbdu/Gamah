
namespace GradeX.Application.Features.Interviews.Commands.Update
{
    public class UpdateInterviewValidator : AbstractValidator<UpdateInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}