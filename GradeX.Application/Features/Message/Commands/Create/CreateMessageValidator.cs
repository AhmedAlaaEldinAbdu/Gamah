

namespace GradeX.Application.Features.Messages.Commands.Create
{
    public class CreateMessageValidator : AbstractValidator<CreateMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
