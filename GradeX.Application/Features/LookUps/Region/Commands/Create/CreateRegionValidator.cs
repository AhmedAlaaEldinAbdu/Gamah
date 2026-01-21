

using GradeX.Domain.Entities.LookUps;

namespace GradeX.Application.Features.Regions.Commands.Create
{
    public class CreateRegionValidator : AbstractValidator<CreateRegionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRegionValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Dto)
         .NotNull().WithMessage("REGION_DATA_REQUIRED");

            // ✅ الاسم العربي
            RuleFor(x => x.Dto.ArabicName)
                .NotEmpty().WithMessage("ARABIC_NAME_REQUIRED")
                .MaximumLength(100).WithMessage("ARABIC_NAME_MAX_LENGTH_100")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("ARABIC_NAME_MUST_BE_IN_ARABIC")
                .MustAsync(async (name, cancellation) =>
                {
                    // التحقق من عدم تكرار الاسم العربي
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.ArabicName == name);
                    return !exists;
                })
                .WithMessage("ARABIC_NAME_ALREADY_EXISTS");

            // ✅ الاسم الإنجليزي
            RuleFor(x => x.Dto.EnglishName)
                .NotEmpty().WithMessage("ENGLISH_NAME_REQUIRED")
                .MaximumLength(100).WithMessage("ENGLISH_NAME_MAX_LENGTH_100")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("ENGLISH_NAME_MUST_BE_IN_ENGLISH")
                .MustAsync(async (name, cancellation) =>
                {
                    // التحقق من عدم تكرار الاسم الإنجليزي
                    var exists = await _unitOfWork.LKRepository<Region>().ExistsAsync(c => c.EnglishName == name);
                    return !exists;
                })
                .WithMessage("ENGLISH_NAME_ALREADY_EXISTS");

            // ✅ التحقق من المنطقة
            RuleFor(x => x.Dto.LKCountryId)
                .NotEmpty().WithMessage("COUNTRY_ID_REQUIRED")
                .MustAsync(async (CountryId, cancellation) =>
                {
                    var regionExists = await _unitOfWork.LKRepository<LKCountries>().ExistsAsync(CountryId);
                    return regionExists;
                })
                .WithMessage("COUNTRY_NOT_FOUND");
        }
    }
}
