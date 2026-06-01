using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Command.UpdateRequestStatus
{
    public class TeacherRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<TeacherRequestEarlyLeaveCommand, ResponseResult<Guid>>
    {
        public async Task<ResponseResult<Guid>> Handle(TeacherRequestEarlyLeaveCommand request, CancellationToken cancellationToken)
        {
            var earlyLeaveRequest = await _unitOfWork.Repository<RequestEarlyLeave>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Include(x => x.Attendance)
                .FirstOrDefaultAsync(cancellationToken);

            if (earlyLeaveRequest is null)
                return ResponseResult<Guid>.Error(_localizer["REQUEST_NOT_FOUND"]);

            if (earlyLeaveRequest.Status != RequestStatus.Pending)
                return ResponseResult<Guid>.Error(_localizer["REQUEST_ALREADY_PROCESSED"]);

            earlyLeaveRequest.Status = request.Status;

            if (request.Status == RequestStatus.Approved)
            {
                var attendance = earlyLeaveRequest.Attendance;

                attendance.Status = AttendanceStatus.EarlyLeave;
                attendance.EarlyLeaveReason = earlyLeaveRequest.Reason;
                attendance.EarlyLeaveTime = earlyLeaveRequest.FromTime;

                await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>().UpdateAsync(attendance);
            }

            await _unitOfWork.Repository<RequestEarlyLeave>().UpdateAsync(earlyLeaveRequest);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<Guid>.Success(earlyLeaveRequest.Id, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}