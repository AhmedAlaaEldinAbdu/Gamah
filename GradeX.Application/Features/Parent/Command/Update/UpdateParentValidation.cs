namespace GradeX.Application.Features.Parent.Command.Update
{
    public class UpdateParentValidation : AbstractValidator<UpdateParentCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateParentValidation(IUnitOfWork unitOfWork , IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            // ✅ تحقق من وجود الـ ID
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer["USER_ID_REQUIRED"]);

            // ✅ الاسم الكامل
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(_localizer["FULL_NAME_REQUIRED"])
                .MaximumLength(150).WithMessage(_localizer["FULL_NAME_MAX_LENGTH_150"]);

            // ✅ البلد
            RuleFor(x => x.LKCountryId)
                .NotEmpty().WithMessage(_localizer["COUNTRY_ID_REQUIRED"])
                .MustAsync(IsValidCountry).WithMessage(_localizer["COUNTRY_NOT_FOUND"]);

            // ✅ اللغة
            RuleFor(x => x.appLanguage)
                .NotNull().WithMessage(_localizer["APP_LANGUAGE_REQUIRED"])
                .IsInEnum().WithMessage(_localizer["INVALID_LANGUAGE"]);

            // ✅ نوع المستخدم
            RuleFor(x => x.UserType)
                .NotNull().WithMessage(_localizer["USER_TYPE_REQUIRED"])
                .IsInEnum().WithMessage(_localizer["INVALID_USER_TYPE"]);

            // ✅ المنطقة (اختيارية، لكن لو فيها قيمة لازم تكون صحيحة)
            RuleFor(x => x.RegionId)
                .MustAsync(IsValidRegion)
                .When(x => x.RegionId.HasValue)
                .WithMessage(_localizer["REGION_NOT_FOUND"]);

            // ✅ المدينة (اختيارية، لكن لو فيها قيمة لازم تكون صحيحة)
            RuleFor(x => x.CityId)
                .MustAsync(IsValidCity)
                .When(x => x.CityId.HasValue)
                .WithMessage(_localizer["CITY_NOT_FOUND"]);

            // ✅ خطوط الطول والعرض (لو اتبعت، لازم تكون ضمن النطاق الصحيح)
            //RuleFor(x => x.Latitude)
            //    .InclusiveBetween(-90, 90)
            //    .When(x => x.Latitude.HasValue)
            //    .WithMessage(_localizer["INVALID_LATITUDE_RANGE"]);

            //RuleFor(x => x.Longitude)
            //    .InclusiveBetween(-180, 180)
            //    .When(x => x.Longitude.HasValue)
            //    .WithMessage(_localizer["INVALID_LONGITUDE_RANGE"]);

            // ✅ عناوين نصية (اختيارية لكن بطول محدود)
            RuleFor(x => x.DistrictName)
                .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.DistrictName))
                .WithMessage(_localizer["DISTRICT_NAME_MAX_LENGTH_100"]);

            RuleFor(x => x.StreetName)
                .MaximumLength(150).When(x => !string.IsNullOrWhiteSpace(x.StreetName))
                .WithMessage(_localizer["STREET_NAME_MAX_LENGTH_150"]);

            RuleFor(x => x.BuildingNumber)
                .MaximumLength(50).When(x => !string.IsNullOrWhiteSpace(x.BuildingNumber))
                .WithMessage(_localizer["BUILDING_NUMBER_MAX_LENGTH_50"]);

            RuleFor(x => x.LocationUrl)
                .MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.LocationUrl))
                .WithMessage(_localizer["LOCATION_URL_MAX_LENGTH_500"]);
        }

        // ✅ تحقق من البلد
        private async Task<bool> IsValidCountry(Guid id, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKCountries>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(cancellationToken);
        }

        // ✅ تحقق من المنطقة
        private async Task<bool> IsValidRegion(Guid? id, CancellationToken cancellationToken)
        {
            if (id == null) return true;
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.City.Region>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(cancellationToken);
        }

        // ✅ تحقق من المدينة
        private async Task<bool> IsValidCity(Guid? id, CancellationToken cancellationToken)
        {
            if (id == null) return true;
            var repo = _unitOfWork.LKRepository<Domain.Entities.LookUps.City.City>();
            return await repo.GetAllAsNoTracking(c => c.Id == id).AnyAsync(cancellationToken);
        }
    }
}
