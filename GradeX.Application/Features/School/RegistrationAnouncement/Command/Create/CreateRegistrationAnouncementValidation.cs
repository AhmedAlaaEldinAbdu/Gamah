namespace GradeX.Application.Features.School.RegistrationAnouncement.Command.Create
{
    public class CreateRegistrationAnouncementValidation
        : AbstractValidator<CreateRegistrationAnouncementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRegistrationAnouncementValidation(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.StartDate)
            .NotEmpty().WithMessage(_localizer["StartDateRequired"]);

            RuleFor(x => x.Dto)
                .Must(x => x.StartDate < x.EndDate)
                .WithMessage(_localizer["StartDateMustBeBeforeEndDate"]);

            RuleFor(x => x.Dto.EndDate)
                .NotEmpty().WithMessage(_localizer["EndDateRequired"])
                .Must(date => date > DateTime.UtcNow)
                .WithMessage(_localizer["EndDateMustBeInFuture"]);

            RuleFor(x => x.Dto.GradeIds)
            .NotNull().WithMessage(_localizer["GRADE_ID_REQUIRED"])
            .NotEmpty().WithMessage(_localizer["GRADE_ID_REQUIRED"]);

            RuleFor(x => x.Dto.GradeIds)
                .Must(ids => ids.Distinct().Count() == ids.Count)
                .WithMessage(_localizer["DUPLICATED_GRADES"]);

            RuleFor(x => x.Dto.GradeIds)
                .MustAsync(async (gradeIds, cancellation) =>
                {
                    if (gradeIds == null || !gradeIds.Any())
                        return false;

                    var count = _unitOfWork.Repository<Grade>()
                        .GetAllAsNoTracking(g => gradeIds.Contains(g.Id))
                        .Count();

                    return count == gradeIds.Count;
                })
                .WithMessage(_localizer["GRADE_DOESNT_EXSIT"]);

        }
    }
}