
namespace GradeX.Application.Features.Materials.Commands.Update
{
    public class UpdateMaterialValidator : AbstractValidator<UpdateMaterialCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMaterialValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}