
namespace GradeX.Application.Features.TeacherMessages.Commands.Update
{
    public class UpdateTeacherMessageValidator : AbstractValidator<UpdateTeacherMessageCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTeacherMessageValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}