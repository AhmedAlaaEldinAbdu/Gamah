

using GradeX.Application.Features.School.Offer.Dtos;

namespace GradeX.Application.Features.School.Offer.Command.Update
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferCommand>
    {
        public UpdateOfferValidator(IUnitOfWork _unitOfWork) 
        {

            RuleFor(x => x.Request.EndDate)
                .GreaterThanOrEqualTo(x => x.Request.StartDate)
                .When(x => x.Request.EndDate != null && x.Request.StartDate != null);
            RuleFor(x => x.Request.NameAr)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage("NAME_MUST_BE_ARABIC");

            RuleFor(x => x.Request.NameEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("NAME_MUST_BE_ENGLISH");
            RuleFor(x  => x)
                .Must(s =>
                {
                    var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.SchoolBrancheId).FirstOrDefault();

                    return entity != null;

                }).WithMessage("SchoolBranchesNotFound")
                 .Must(x =>
                 {
                if (x.Request.OfferType == OfferType.Amount && x.Request.Amount == null)
                    return false;

                return true;
                
            }).WithMessage("An amount must be entered when selecting a Amount type.")
                 .Must(x =>
                 {
                 if (x.Request.OfferType == OfferType.Percentage && x.Request.Percentage == null)
                         return false;

                     return true;

                 }).WithMessage("An Percentage must be entered when selecting a Percentage type.");
        }
    }
}
