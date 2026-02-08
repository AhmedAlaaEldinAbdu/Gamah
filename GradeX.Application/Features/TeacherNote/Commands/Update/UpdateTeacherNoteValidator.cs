
namespace GradeX.Application.Features.TeacherNotes.Commands.Update
{
    public class UpdateTeacherNoteValidator : AbstractValidator<UpdateTeacherNoteCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTeacherNoteValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}