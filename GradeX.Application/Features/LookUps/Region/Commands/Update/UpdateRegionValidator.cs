
using GradeX.Domain.Entities.LookUps;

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

            // ✅ الاسم العربي
            RuleFor(x => x.Dto.ArabicName)
                .NotEmpty().WithMessage(_localizer["ARABIC_NAME_REQUIRED"])
                .MaximumLength(100).WithMessage(_localizer["ARABIC_NAME_MAX_LENGTH_100"])
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage(_localizer["ARABIC_NAME_MUST_BE_IN_ARABIC"])
                .MustAsync(async (command, name, cancellation) =>
                {
                    // التحقق من عدم تكرار الاسم العربي
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.ArabicName == name && c.Id != command.Id);
                    return !exists;
                })
                .WithMessage(_localizer["ARABIC_NAME_ALREADY_EXISTS"]);

            // ✅ الاسم الإنجليزي
            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage(_localizer["ENGLISH_NAME_REQUIRED"])
                .MaximumLength(100).WithMessage(_localizer["ENGLISH_NAME_MAX_LENGTH_100"])
                .Matches(@"^[a-zA-Z\s]+$").WithMessage(_localizer["ENGLISH_NAME_MUST_BE_IN_ENGLISH"])
                .MustAsync(async (Command,name, cancellation) =>
                {
                    // التحقق من عدم تكرار الاسم الإنجليزي
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.EnglishName == name&&c.Id!= Command.Id);
                    return !exists;
                })
                .WithMessage(_localizer["ENGLISH_NAME_ALREADY_EXISTS"]);

            // ✅ التحقق من المنطقة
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





