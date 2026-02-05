
namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Delete
{
    public class DeleteRegistrationAdvertisementValidator : AbstractValidator<DeleteRegistrationAdvertisementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRegistrationAdvertisementValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("RegistrationAdvertisement.IdRequired");
        }
    }
}
