namespace GradeX.Application.Features.Citys.Commands.Create
{
    public class CreateCityValidator : AbstractValidator<CreateCityCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCityValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("CITY_DATA_REQUIRED");

            // ✅ الاسم العربي
            RuleFor(x => x.Dto.ArabicName)
                .NotEmpty().WithMessage("ARABIC_NAME_REQUIRED")
                .MaximumLength(100).WithMessage("ARABIC_NAME_MAX_LENGTH_100")
                .Matches(@"^[\u0600-\u06FF\s]+$").WithMessage("ARABIC_NAME_MUST_BE_IN_ARABIC")
                .MustAsync(async (name, cancellation) =>
                {
                    // التحقق من عدم تكرار الاسم العربي
                    var exists = await _unitOfWork.LKRepository<City>().ExistsAsync(c => c.ArabicName == name);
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
                    var exists = await _unitOfWork.LKRepository<City>().ExistsAsync(c => c.EnglishName == name);
                    return !exists;
                })
                .WithMessage("ENGLISH_NAME_ALREADY_EXISTS");

            // ✅ التحقق من المنطقة
            RuleFor(x => x.Dto.RegionId)
                .NotEmpty().WithMessage("REGION_ID_REQUIRED")
                .MustAsync(async (regionId, cancellation) =>
                {
                    var regionExists = await _unitOfWork.LKRepository<Region>().ExistsAsync(regionId);
                    return regionExists;
                })
                .WithMessage("REGION_NOT_FOUND");
        }
    }
}
