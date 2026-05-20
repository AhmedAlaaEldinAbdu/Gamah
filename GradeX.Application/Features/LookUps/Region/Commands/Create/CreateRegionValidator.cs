namespace GradeX.Application.Features.Regions.Commands.Create
{
    public class CreateRegionValidator : AbstractValidator<CreateRegionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRegionValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto.ArabicName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .MaximumLength(100).WithMessage(_localizer["NAME_MAX_LENGTH_100"])
                .MustAsync(async (name, cancellation) =>
                {
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.ArabicName == name);
                    return !exists;
                })
                .WithMessage(_localizer["NAME_ALREADY_EXISTS"]);

            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .MaximumLength(100).WithMessage(_localizer["NAME_MAX_LENGTH_100"])
                .MustAsync(async (name, cancellation) =>
                {
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.EnglishName == name);
                    return !exists;
                })
                .WithMessage(_localizer["NAME_ALREADY_EXISTS"]);

            RuleFor(x => x.Dto.LKCountryId)
                .NotEmpty().WithMessage(_localizer["COUNTRY_ID_REQUIRED"])
                .MustAsync(async (CountryId, cancellation) =>
                {
                    var regionExists = await _unitOfWork.LKRepository<LKCountries>().ExistsAsync(CountryId);
                    return regionExists;
                })
                .WithMessage(_localizer["COUNTRY_NOT_FOUND"]);
        }
    }
}
