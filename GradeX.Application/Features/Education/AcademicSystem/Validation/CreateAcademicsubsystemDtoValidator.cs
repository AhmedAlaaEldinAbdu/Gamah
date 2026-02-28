using GradeX.Application.Features.Education.AcademicSystem.Dtos;

namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class CreateAcademicsubsystemDtoValidator : AbstractValidator<CreateAcademicsubsystemDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        

        public CreateAcademicsubsystemDtoValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;


            RuleFor(x => x.NameAr)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ARABIC"]);

            RuleFor(x => x.NameEn)
                .NotEmpty().WithMessage(_localizer["NAME_IS_REQUIRED"])
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage(_localizer["NAME_MUST_BE_ENGLISH"]);

            RuleFor(x => x.SubSystemIds)
                .MustAsync(AllSubSystemsExist)
                .WithMessage(_localizer["ONE_OR_MORE_SUBSYSTEMS_NOT_FOUND"]);

            RuleFor(x => x.CountryIds)
                .MustAsync(AllCountriesExist)
                .WithMessage(_localizer["ONE_OR_MORE_COUNTRIES_NOT_FOUND"]);
        }

        private async Task<bool> AllSubSystemsExist(List<Guid> subSystemIds, CancellationToken cancellationToken)
        {
            if (subSystemIds == null || !subSystemIds.Any()) return true;

            var existing = await _unitOfWork.Repository<GradeX.Domain.Entities.Education.AcademicSubSystem>()
                .GetAllAsNoTracking(s => subSystemIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            return !subSystemIds.Except(existing).Any();
        }
        private async Task<bool> AllCountriesExist(List<Guid> countryIds, CancellationToken cancellationToken)
        {
            if (countryIds == null || !countryIds.Any()) return true;

            var existing = await _unitOfWork
                .LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAllAsNoTracking(c => countryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);

            return !countryIds.Except(existing).Any();
        }
    }
}
