

using FluentValidation;

namespace GradeX.Application.Features.School.Offer.Command.Create
{
    public class CreateOfferValidator : AbstractValidator<CreateOfferCommand>
    {
        public CreateOfferValidator(IUnitOfWork _unitOfWork) 
        {
            RuleFor(s => s)
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.SchoolBrancheId).FirstOrDefault();

               return entity != null;

           }).WithMessage("SchoolBranchesNotFound");
            //.Must(s =>
            //{
            //    foreach(var item in s.Request)
            //    {
            //        if (item.OfferType == OfferType.Amount && item.Amount == null)
            //            return false;

                     
            //    }
            //    return true;

            //}).WithMessage("An amount must be entered when selecting a Amount type.")
            //.Must(s =>
            // {
            //     foreach (var item in s.Request)
            //     {
            //         if (item.OfferType == OfferType.Percentage && item.Percentage == null)
            //             return false;

            //     }
            //     return true;

             //}).WithMessage("An Percentage must be entered when selecting a Percentage type.");
        }
    }
}
