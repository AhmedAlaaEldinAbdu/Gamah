

namespace GradeX.Application.Features.Books.Commands.Create
{
    public class CreateBookValidator : AbstractValidator<CreateBookCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateBookValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
