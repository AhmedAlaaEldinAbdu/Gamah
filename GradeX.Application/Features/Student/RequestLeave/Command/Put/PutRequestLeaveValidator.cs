namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutStudentRequestLeaveValidator : AbstractValidator<PutStudentRequestEarlyLeaveCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        public PutStudentRequestLeaveValidator(IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.SchoolBranchId)
                .MustAsync(async (id, ct) =>
                {
                    var exists = await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                        .GetAllAsNoTracking(x => x.Id == id)
                        .AnyAsync(ct);
                    return exists;
                })
                .WithMessage(_localizer["SCHOOL_NOT_FOUND"]);

            RuleFor(x => x)
                .Must(cmd => cmd.FromTime < cmd.ToTime)
                .WithMessage(_localizer["FromTimeMustBeEarlierThanToTime"]);
        }
    }
}