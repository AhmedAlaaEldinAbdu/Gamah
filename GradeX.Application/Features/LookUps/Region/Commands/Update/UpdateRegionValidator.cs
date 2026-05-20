namespace GradeX.Application.Features.Regions.Commands.Update
{
    public class UpdateRegionValidator : AbstractValidator<UpdateRegionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRegionValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto)
            .NotNull().WithMessage("REGION_DATA_REQUIRED");

            RuleFor(x => x.Dto.ArabicName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .MaximumLength(100).WithMessage(_localizer["NAME_MAX_LENGTH_100"])
                .MustAsync(async (command, name, cancellation) =>
                {
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.ArabicName == name && c.Id != command.Id);
                    return !exists;
                })
                .WithMessage(_localizer["NAME_ALREADY_EXISTS"]);

            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .MaximumLength(100).WithMessage(_localizer["NAME_MAX_LENGTH_100"])
                .MustAsync(async (Command, name, cancellation) =>
                {
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.EnglishName == name && c.Id != Command.Id);
                    return !exists;
                })
                .WithMessage(_localizer["NAME_ALREADY_EXISTS"]);

            RuleFor(x => x.Dto.LKCountryId)
                .NotEmpty().WithMessage(_localizer["COUNTRY_ID_REQUIRED"])
                .MustAsync(async (CountryId, cancellation) =>
                {
                    var CountryExists = await _unitOfWork.LKRepository<LKCountries>().ExistsAsync(CountryId);
                    return CountryExists;
                })
                .WithMessage(_localizer["COUNTRY_NOT_FOUND"]);
        }
    }
}





