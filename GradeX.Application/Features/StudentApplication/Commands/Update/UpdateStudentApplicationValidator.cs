
namespace GradeX.Application.Features.StudentApplications.Commands.Update
{
    public class UpdateStudentApplicationValidator : AbstractValidator<UpdateStudentApplicationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentApplicationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}