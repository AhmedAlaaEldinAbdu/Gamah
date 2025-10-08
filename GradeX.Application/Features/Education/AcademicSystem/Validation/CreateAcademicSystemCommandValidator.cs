
using FluentValidation;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class CreateAcademicSystemCommandValidator : AbstractValidator<CreateAcademicSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_TYPE_IS_REQUIRED")
                    .IsInEnum().WithMessage("ACADEMIC_SYSTEM_TYPE_INVALID");


            RuleFor(x => x.SubSystemIds)
                .MustAsync(AllSubSystemsExist)
                .WithMessage((cmd, ids) =>
                {
                    var missing = string.Join(", ", ids); // سيتم تحديثه بالخطوة async
                    return $"SUBSYSTEMS_NOT_FOUND: {missing}";
                });

            RuleFor(x => x.CountryIds)
                .MustAsync(AllCountriesExist)
                .WithMessage((cmd, ids) =>
                {
                    var missing = string.Join(", ", ids); // سيتم تحديثه بالخطوة async
                    return $"COUNTRIES_NOT_FOUND: {missing}";
                });
        }

        private async Task<bool> AllSubSystemsExist(List<Guid> subSystemIds, CancellationToken cancellationToken)
        {
            if (subSystemIds == null || !subSystemIds.Any()) return true;

            var existing = await _unitOfWork.Repository<GradeX.Domain.Entities.Education.AcademicSubSystem>()
                .GetAllAsNoTracking(s => subSystemIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            var missing = subSystemIds.Except(existing).ToList();

            if (missing.Any())
            {
                RuleContextMissingSubSystems.Value = missing;
                return false;
            }

            return true;
        }

        private async Task<bool> AllCountriesExist(List<Guid> countryIds, CancellationToken cancellationToken)
        {
            if (countryIds == null || !countryIds.Any()) return true;

            var existing = await _unitOfWork.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAllAsNoTracking(c => countryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);

            var missing = countryIds.Except(existing).ToList();

            if (missing.Any())
            {
                RuleContextMissingCountries.Value = missing;
                return false;
            }

            return true;
        }

        public static AsyncLocal<List<Guid>> RuleContextMissingSubSystems = new();
        public static AsyncLocal<List<Guid>> RuleContextMissingCountries = new();
    }
}
