

using FluentValidation;
using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class CreateTuitionFeeValidator : AbstractValidator<CreateTuitionFeesRequest>
    {
        public CreateTuitionFeeValidator(IUnitOfWork _unitOfWork) 
        {
            RuleFor(s => s)
          .Must(s =>
          {
              var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.SchoolBrancheId).FirstOrDefault();

              return entity != null;

          }).WithMessage("SchoolBranchesNotFound")
          .Must(s =>
          {
              var entity = _unitOfWork.Repository<Domain.Entities.Education.Grade>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.GradeId).FirstOrDefault();

              return entity != null;

          }).WithMessage("GradeNotFound");


            When(x => x.InstallmentPlansDto != null && x.InstallmentPlansDto.Any(), () =>
            {
                RuleForEach(x => x.InstallmentPlansDto)
                    .SetValidator(new InstallmentPlanValidator());
            });

            When(x => x.TuitionFeesServicesDto != null && x.TuitionFeesServicesDto.Any(), () =>
            {
                RuleForEach(x => x.TuitionFeesServicesDto)
                    .SetValidator(new TuitionFeesServiceValidator());
            });

            When(x => x.TuitionFeesPaidServicesDto != null && x.TuitionFeesPaidServicesDto.Any(), () =>
            {
                RuleForEach(x => x.TuitionFeesPaidServicesDto)
                    .SetValidator(new TuitionFeesPaidServiceValidator());
            });
        }
    }
}
