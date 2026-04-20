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

            });
        }

   

    }
}
