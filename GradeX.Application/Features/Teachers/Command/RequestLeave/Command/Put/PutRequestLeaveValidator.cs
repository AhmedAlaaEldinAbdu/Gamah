using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutRequestLeaveValidator : AbstractValidator<PutRequestEarlyLeaveCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PutRequestLeaveValidator(IUnitOfWork unitOfWork)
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
                .WithMessage("SCHOOL_NOT_FOUND");

            RuleFor(x => x.TeacherId)
                .MustAsync(async (id, ct) =>
                {
                    var exists = await _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                        .GetAllAsNoTracking(x => x.Id == id)
                        .AnyAsync(ct);
                    return exists;
                })
                .WithMessage("TEACHER_NOT_FOUND");

            RuleFor(x => x.AttendanceId)
                .MustAsync(async (id, ct) =>
                {
                    var exists = await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                        .GetAllAsNoTracking(x => x.Id == id)
                        .AnyAsync(ct);
                    return exists;
                })
                .WithMessage("ATTENDANCE_NOT_FOUND");

            RuleFor(x => x)
                .MustAsync(async (cmd, ct) =>
                {
                    var existing = await _unitOfWork.Repository<RequestEarlyLeave>()
                        .GetAllAsNoTracking(x => x.AttendanceId == cmd.AttendanceId)
                        .FirstOrDefaultAsync(ct);
                    return existing == null;
                })
                .WithMessage("YouAlreadySubmittedALeaveRequestForThisAttendance");

            RuleFor(x => x)
            .Must(cmd => cmd.FromTime < cmd.ToTime)
            .WithMessage("FromTimeMustBeEarlierThanToTime");
        }
    }
}
