namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Update
{
    public class UpdateRegistrationAdvertisementValidator : AbstractValidator<UpdateRegistrationAdvertisementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRegistrationAdvertisementValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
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

                // ✅ يتأكد إن السجل موجود
                RuleFor(x => x.Id)
                    .MustAsync(AdvertisementExists)
                    .WithMessage(_localizer["RegistrationAdvertisementNotFound"]);


            });
        }

        private async Task<bool> AdvertisementExists(Guid id, CancellationToken ct)
        {
            return await _unitOfWork.Repository<RegistrationAdvertisement>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id, ct);
        }

    
    }
}
