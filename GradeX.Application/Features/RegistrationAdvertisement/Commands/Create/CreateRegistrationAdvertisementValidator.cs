using FluentValidation;
using GradeX.Application.Common.Interfaces; // عدّل حسب مكان IUnitOfWork عندك
using GradeX.Domain.Entities.RegistrationAdvertisements;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Create
{
    public class CreateRegistrationAdvertisementValidator : AbstractValidator<CreateRegistrationAdvertisementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRegistrationAdvertisementValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Dto).NotNull().WithMessage("Dto is required.");

            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.LKSchoolStageId)
                    .NotEmpty().WithMessage("School stage is required.");

                RuleFor(x => x.Dto.StartDate)
                    .NotEmpty().WithMessage("StartDate is required.");

                RuleFor(x => x.Dto.EndDate)
                    .NotEmpty().WithMessage("EndDate is required.")
                    .GreaterThan(x => x.Dto.StartDate)
                    .WithMessage("EndDate must be greater than StartDate.");

                // اختياري: منع إعلان في الماضي
                RuleFor(x => x.Dto.StartDate)
                    .Must(d => d.Date >= DateTime.Now.Date)
                    .WithMessage("StartDate cannot be in the past.");

                // ✅ اختياري (مهم): منع تداخل فترة إعلان لنفس LKSchoolStageId
                RuleFor(x => x.Dto)
                    .MustAsync(NoOverlappingAdvertisement)
                    .WithMessage("There is already an advertisement for this stage that overlaps with the selected date range.");
            });
        }

        private async Task<bool> NoOverlappingAdvertisement(
         CreateRegistrationAdvertisementDto dto,
         CancellationToken ct)
        {
            var existsOverlap = await _unitOfWork
                .Repository<RegistrationAdvertisement>()
                .GetAllAsTracking()
                .AnyAsync(x =>
                    x.LKSchoolStageId == dto.LKSchoolStageId &&
                    x.StartDate <= dto.EndDate &&
                    x.EndDate >= dto.StartDate,
                ct);

            return !existsOverlap;
        }

    }
}
