using FluentValidation;
using GradeX.Domain.Entities.RegistrationAdvertisements;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.RegistrationAdvertisements.Commands.Update
{
    public class UpdateRegistrationAdvertisementValidator : AbstractValidator<UpdateRegistrationAdvertisementCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRegistrationAdvertisementValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;


            When(x => x.Dto != null, () =>
            {
                RuleFor(x => x.Dto.LKSchoolStageId)
                    .NotEmpty().WithMessage(_localizer["SCHOOL_STAGE_REQUIRED"]);

                RuleFor(x => x.Dto.StartDate)
                    .NotEmpty().WithMessage(_localizer["StartDateRequired"]);

                RuleFor(x => x.Dto.EndDate)
                    .NotEmpty().WithMessage(_localizer["EndDateRequired"])
                    .GreaterThan(x => x.Dto.StartDate)
                    .WithMessage(_localizer["EndDateMustBeGreaterThanStartDate"]);

                // ✅ يتأكد إن السجل موجود
                RuleFor(x => x.Id)
                    .MustAsync(AdvertisementExists)
                    .WithMessage(_localizer["RegistrationAdvertisementNotFound"]);

                // ✅ منع التداخل مع استثناء نفس الإعلان
                RuleFor(x => x)
                    .MustAsync(NoOverlappingAdvertisementExceptSelf)
                    .WithMessage(_localizer["ThereIsAlreadyAnAdvertisementForThisStageThatOverlapsWithTheSelectedDateRange"]);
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
