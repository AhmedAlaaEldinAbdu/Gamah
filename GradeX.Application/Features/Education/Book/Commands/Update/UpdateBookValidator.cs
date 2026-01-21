
namespace GradeX.Application.Features.Books.Commands.Update
{
    public class UpdateBookValidator : AbstractValidator<UpdateBookCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBookValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}