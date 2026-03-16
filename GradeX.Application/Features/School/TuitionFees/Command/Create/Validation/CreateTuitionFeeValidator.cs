using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create.Validation
{
    public class CreateTuitionFeeValidator : AbstractValidator<CreateTuitionFeesRequest>
    {
        public CreateTuitionFeeValidator(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            RuleFor(s => s)
          .Must(s =>
          {
              var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.SchoolBrancheId).FirstOrDefault();

              return entity != null;

          }).WithMessage(_localizer["SCHOOL_BRANCH_NOT_FOUND"])
          .Must(s =>
          {
              var entity = _unitOfWork.Repository<Domain.Entities.Education.Grade>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.GradeId).FirstOrDefault();

              return entity != null;

          }).WithMessage(_localizer["GRADE_NOT_FOUND"]);


            When(x => x.InstallmentPlansDto != null && x.InstallmentPlansDto.Any(), () =>
            {
                RuleForEach(x => x.InstallmentPlansDto)
                    .SetValidator(new InstallmentPlanValidator(_localizer));
            });

            When(x => x.TuitionFeesServicesDto != null && x.TuitionFeesServicesDto.Any(), () =>
            {
                RuleForEach(x => x.TuitionFeesServicesDto)
                    .SetValidator(new TuitionFeesServiceValidator(_localizer));
            });

            When(x => x.TuitionFeesPaidServicesDto != null && x.TuitionFeesPaidServicesDto.Any(), () =>
            {
                RuleForEach(x => x.TuitionFeesPaidServicesDto)
                    .SetValidator(new TuitionFeesPaidServiceValidator(_localizer));
            });
        }
    }
}
