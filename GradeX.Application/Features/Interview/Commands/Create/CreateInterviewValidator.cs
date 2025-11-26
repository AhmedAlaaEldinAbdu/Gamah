

namespace GradeX.Application.Features.Interviews.Commands.Create
{
    public class CreateInterviewValidator : AbstractValidator<CreateInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
