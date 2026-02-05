using FluentValidation;
using GradeX.Domain.Entities.RegistrationAdvertisements;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Update
{
    public class UpdateRegistrationAdvertisementValidator : AbstractValidator<UpdateRegistrationAdvertisementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRegistrationAdvertisementValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(x => x.Dto)
                .NotNull().WithMessage("Dto is required.");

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

                // ✅ يتأكد إن السجل موجود
                RuleFor(x => x.Id)
                    .MustAsync(AdvertisementExists)
                    .WithMessage("RegistrationAdvertisement not found.");

                // ✅ منع التداخل مع استثناء نفس الإعلان
                RuleFor(x => x)
                    .MustAsync(NoOverlappingAdvertisementExceptSelf)
                    .WithMessage("There is already an advertisement for this stage that overlaps with the selected date range.");
            });
        }

        private async Task<bool> AdvertisementExists(Guid id, CancellationToken ct)
        {
            return await _unitOfWork.Repository<RegistrationAdvertisement>()
                .GetAllNoTracking()
                .AnyAsync(x => x.Id == id, ct);
        }

        private async Task<bool> NoOverlappingAdvertisementExceptSelf(
            UpdateRegistrationAdvertisementCommand cmd,
            CancellationToken ct)
        {
            var dto = cmd.Dto;

            var existsOverlap = await _unitOfWork.Repository<RegistrationAdvertisement>()
                .GetAllAsTracking()
                .AnyAsync(x =>
                    x.Id != cmd.Id && // استثناء نفس السجل
                    x.LKSchoolStageId == dto.LKSchoolStageId &&
                    x.StartDate <= dto.EndDate &&
                    x.EndDate >= dto.StartDate,
                ct);

            return !existsOverlap;
        }
    }
}
