
namespace GradeX.Application.Features.Materials.Commands.Delete
{
    public class DeleteMaterialValidator : AbstractValidator<DeleteMaterialCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMaterialValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Material.IdRequired");
        }
    }
}
