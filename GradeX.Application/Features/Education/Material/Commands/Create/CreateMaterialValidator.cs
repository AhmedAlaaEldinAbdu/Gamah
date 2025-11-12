

namespace GradeX.Application.Features.Materials.Commands.Create
{
    public class CreateMaterialValidator : AbstractValidator<CreateMaterialCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMaterialValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
