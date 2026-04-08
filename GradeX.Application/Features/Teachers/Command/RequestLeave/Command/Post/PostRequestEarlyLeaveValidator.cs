using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostRequestLeaveValidator : AbstractValidator<PostRequestLeaveCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        public PostRequestLeaveValidator(IUnitOfWork unitOfWork, ICurrentUser currentUser,
            IStringLocalizer<SharedResource> _localizer)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;

            RuleFor(x => x.Dto.SchoolBranchId)
                .MustAsync(async (id, ct) =>
                {
                    var exists = await _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>()
                        .GetAllAsNoTracking(x => x.Id == id)
                        .AnyAsync(ct);
                    return exists;
                })
                .WithMessage(_localizer["SCHOOL_NOT_FOUND"]);

            RuleFor(x => x)
                .MustAsync(async (cmd, ct) =>
                {
                    var userId = _currentUser.Id.ToString();
                    var teacher = await _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                        .GetAllAsNoTracking(t => t.UserId == userId)
                        .FirstOrDefaultAsync(ct);

                    var today = DateTime.UtcNow.Date;
                    var attendance = await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                        .GetAllAsNoTracking(a => a.TeacherId == teacher.Id && a.Date.Date == today)
                        .FirstOrDefaultAsync(ct);

                    if (attendance == null)
                        return true;

                    var existingLeave = await _unitOfWork.Repository<RequestEarlyLeave>()
                        .GetAllAsNoTracking(l => l.AttendanceId == attendance.Id)
                        .AnyAsync(ct);

                    return !existingLeave;
                })
                .WithMessage(_localizer["YouAlreadySubmittedALeaveRequestForToday"]);

            RuleFor(x => x)
                .Must(cmd => cmd.Dto.FromTime < cmd.Dto.ToTime)
                .WithMessage(_localizer["FromTimeMustBeEarlierThanToTime"]);
        }
    }
}