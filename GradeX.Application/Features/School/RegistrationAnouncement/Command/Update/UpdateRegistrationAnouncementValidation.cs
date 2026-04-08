using GradeX.Application.Features.School.RegistrationAnouncement.Command.Update;

public class UpdateRegistrationAnouncementValidation : AbstractValidator<UpdateRegistrationAnouncementCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRegistrationAnouncementValidation(
        IUnitOfWork unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Dto.Id)
            .NotEmpty().WithMessage(_localizer["ID_REQUIRED"])
            .MustAsync(async (id, ct) =>
                await _unitOfWork.Repository<GradeX.Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                    .GetAllAsNoTracking(x => x.Id == id)
                    .AnyAsync(ct))
            .WithMessage(_localizer["NOT_FOUND"]);

        RuleFor(x => x.Dto.StartDate)
            .NotEmpty().WithMessage(_localizer["StartDateRequired"]);

        RuleFor(x => x.Dto.EndDate)
            .NotEmpty().WithMessage(_localizer["EndDateRequired"])
             .Must(date => date > DateTime.UtcNow)
             .WithMessage(_localizer["EndDateMustBeInFuture"])
             .GreaterThan(x => x.Dto.StartDate)
             .WithMessage(_localizer["EndDateMustBeLaterThanStartDate"]);

        RuleFor(x => x.Dto.GradeIds)
            .NotNull().WithMessage(_localizer["GRADE_ID_REQUIRED"])
            .NotEmpty().WithMessage(_localizer["GRADE_ID_REQUIRED"]);

        RuleFor(x => x.Dto.GradeIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage(_localizer["DUPLICATED_GRADES"]);

        RuleFor(x => x.Dto.GradeIds)
            .MustAsync(async (ids, ct) =>
            {
                var count = await _unitOfWork.Repository<Grade>()
                    .GetAllAsNoTracking(g => ids.Contains(g.Id))
                    .CountAsync(ct);

                return count == ids.Count;
            })
            .WithMessage(_localizer["GRADE_DOESNT_EXSIT"]);
    }
}