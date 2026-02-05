
namespace GradeX.Application.Features.StudentInterviews.Commands.Update
{
    public class UpdateStudentInterviewValidator : AbstractValidator<UpdateStudentInterviewCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentInterviewValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}