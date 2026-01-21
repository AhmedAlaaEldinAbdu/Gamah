
namespace GradeX.Application.Features.Offers.Commands.Update
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOfferValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}