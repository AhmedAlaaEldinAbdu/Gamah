

using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Command.Update
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferRequest>
    {
        public UpdateOfferValidator(IUnitOfWork _unitOfWork) 
        {

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.EndDate != null && x.StartDate != null);
            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");
            RuleFor(x  => x)
                .Must(s =>
                {
                    var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.SchoolBrancheId).FirstOrDefault();

                    return entity != null;

                }).WithMessage("SchoolBranchesNotFound")
                 .Must(x =>
                 {
                if (x.OfferType == OfferType.Amount && x.Amount == null)
                    return false;

                return true;
                
            }).WithMessage("An amount must be entered when selecting a Amount type.")
                 .Must(x =>
                 {
                 if (x.OfferType == OfferType.Percentage && x.Percentage == null)
                         return false;

                     return true;

                 }).WithMessage("An Percentage must be entered when selecting a Percentage type.");
        }
    }
}
