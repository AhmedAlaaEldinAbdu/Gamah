
namespace GradeX.Application.Features.Messages.Commands.Update
{
    public class UpdateMessageValidator : AbstractValidator<UpdateMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}