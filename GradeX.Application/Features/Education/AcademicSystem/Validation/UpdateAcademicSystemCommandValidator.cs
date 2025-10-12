
using FluentValidation;
using GradeX.Application.Features.Education.AcademicSystems.Command.UpdateAcademicSystem;
using GradeX.Infrastructure.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Education.AcademicSystem.Validation
{
    public class UpdateAcademicSystemCommandValidator : AbstractValidator<UpdateAcademicSystemCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicSystemCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_ID_IS_REQUIRED")
                .MustAsync(AcademicSystemExists)
                .WithMessage("ACADEMIC_SYSTEM_NOT_FOUND");

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("ACADEMIC_SYSTEM_TYPE_IS_REQUIRED")
                    .IsInEnum().WithMessage("ACADEMIC_SYSTEM_TYPE_INVALID");
            

            RuleFor(x => x.SubSystemIds)
                .MustAsync(AllSubSystemsExist)
                .WithMessage((cmd, ids) =>
                {
                    var missing = string.Join(", ", ids);
                    return $"SUBSYSTEMS_NOT_FOUND: {missing}";
                });

            RuleFor(x => x.CountryIds)
                .MustAsync(AllCountriesExist)
                .WithMessage((cmd, ids) =>
                {
                    var missing = string.Join(", ", ids);
                    return $"COUNTRIES_NOT_FOUND: {missing}";
                });
        }

        private async Task<bool> AcademicSystemExists(Guid id, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.Repository<GradeX.Domain.Entities.Education.AcademicSystem>()
                .GetAllAsNoTracking(a => a.Id == id)
                .AnyAsync(cancellationToken);

            return exists;
        }

        private async Task<bool> AllSubSystemsExist(List<Guid> subSystemIds, CancellationToken cancellationToken)
        {
            if (subSystemIds == null || !subSystemIds.Any()) return true;

            var existing = await _unitOfWork.Repository<GradeX.Domain.Entities.Education.AcademicSubSystem>()
                .GetAllAsNoTracking(s => subSystemIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            var missing = subSystemIds.Except(existing).ToList();
            return !missing.Any();
        }

        private async Task<bool> AllCountriesExist(List<Guid> countryIds, CancellationToken cancellationToken)
        {
            if (countryIds == null || !countryIds.Any()) return true;

            var existing = await _unitOfWork.LKRepository<GradeX.Domain.Entities.LookUps.LKCountries>()
                .GetAllAsNoTracking(c => countryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);

            var missing = countryIds.Except(existing).ToList();
            return !missing.Any();
        }
    }
}
