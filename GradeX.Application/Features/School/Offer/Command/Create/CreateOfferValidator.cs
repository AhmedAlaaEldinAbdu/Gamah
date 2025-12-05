
using GradeX.Application.Features.School.Offer.Command.Update;

namespace GradeX.Application.Features.School.Offer.Command.Create
{
    public class CreateOfferValidator : AbstractValidator<CreateOfferCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateOfferValidator(IUnitOfWork unitOfWork)
        {

            RuleFor(x => x)
             .Must(s =>
             {
                 var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.SchoolBrancheId).FirstOrDefault();

                 return entity != null;

             }).WithMessage("SchoolBranchesNotFound");
            When(x => x.Request != null && x.Request.Any(), () =>
            {
                RuleForEach(x => x.Request)
                    .SetValidator(new OfferReestValidator(_unitOfWork));
            });
            _unitOfWork = unitOfWork;
        }
    }
}
