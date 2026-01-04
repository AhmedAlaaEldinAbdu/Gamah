
namespace GradeX.Application.Features.Offers.Commands.Delete
{
    public class DeleteOfferValidator : AbstractValidator<DeleteOfferCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteOfferValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Offer.IdRequired");
        }
    }
}
