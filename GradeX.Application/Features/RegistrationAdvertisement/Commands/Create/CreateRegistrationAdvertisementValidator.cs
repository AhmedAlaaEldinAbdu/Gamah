namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Create
{
    public class CreateRegistrationAdvertisementValidator : AbstractValidator<CreateRegistrationAdvertisementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRegistrationAdvertisementValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.LKSchoolStageId)
                    .NotEmpty().WithMessage(_localizer["SCHOOL_STAGE_REQUIRED"]);

                RuleFor(x => x.Dto.StartDate)
                    .NotEmpty().WithMessage(_localizer["StartDateRequired"]);

                RuleFor(x => x.Dto.EndDate)
                    .NotEmpty().WithMessage(_localizer["EndDateRequired"])
                    .GreaterThan(x => x.Dto.StartDate)
                    .WithMessage(_localizer["EndDateMustBeGreaterThanStartDate"]);

                // اختياري: منع إعلان في الماضي
                RuleFor(x => x.Dto.StartDate)
                    .Must(d => d.Date >= DateTime.Now.Date)
                    .WithMessage(_localizer["StartDateCannotBeInThePast"]);

                // ✅ اختياري (مهم): منع تداخل فترة إعلان لنفس LKSchoolStageId
                RuleFor(x => x.Dto)
                    .MustAsync(NoOverlappingAdvertisement)
                    .WithMessage(_localizer["ThereIsAlreadyAnAdvertisementForThisStageThatOverlapsWithTheSelectedDateRange"]);
            });
        }

        private async Task<bool> NoOverlappingAdvertisement(
         CreateRegistrationAdvertisementDto dto,
         CancellationToken ct)
        {
            var existsOverlap = await _unitOfWork
                .Repository<RegistrationAdvertisement>()
                .GetAllAsTracking()
                .AnyAsync(x =>
                    x.LKSchoolStageId == dto.LKSchoolStageId &&
                    x.StartDate <= dto.EndDate &&
                    x.EndDate >= dto.StartDate,
                ct);

            return !existsOverlap;
        }

    }
}
