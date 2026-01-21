
namespace GradeX.Application.Features.Citys.Commands.Delete
{
    public class DeleteCityValidator : AbstractValidator<DeleteCityCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCityValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("City.IdRequired");
        }
    }
}
