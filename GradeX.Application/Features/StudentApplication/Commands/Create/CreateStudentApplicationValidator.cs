

namespace GradeX.Application.Features.StudentApplications.Commands.Create
{
    public class CreateStudentApplicationValidator : AbstractValidator<CreateStudentApplicationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentApplicationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
