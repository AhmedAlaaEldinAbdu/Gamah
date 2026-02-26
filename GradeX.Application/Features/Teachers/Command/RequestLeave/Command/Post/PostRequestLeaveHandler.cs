using GradeX.Application.Common.Response.Exceptions;
using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostRequestLeaveHandler(
        IUnitOfWork _unitOfWork,
        IWebHostEnvironment _hosting, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<PostRequestLeaveCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(
            PostRequestLeaveCommand request,
            CancellationToken cancellationToken)
        {

            var today = DateTime.UtcNow.Date;

            // ===== Get Teacher =====
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                .GetAllAsTracking(x => x.Id == request.TeacherId)
                .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            // ===== Get Today Attendance =====
            var attendance = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                .GetAllAsTracking(a => a.TeacherId == request.TeacherId && a.Date == today)
                .FirstOrDefault();

            if (attendance == null)
                throw new NotFoundException(_localizer["ATTENDANCE_NOT_FOUND_FOR_TODAY"]);
            var attachments = new List<EarlyLeaveAttachment>();

            if (request.Attachment != null)
            {
                var path = await Upload.UploadFileSmartAsync(
                    request.Attachment,
                    _hosting,
                    "RequestLeaves");

                attachments.Add(new EarlyLeaveAttachment
                {
                    FilePath = path,
                    FileName = request.Attachment.FileName,
                });
            }

            var leaveRequest = new Domain.Entities.Attendance.RequestEarlyLeave
            {
                TeacherId = request.TeacherId,
                AttendanceId = attendance.Id,
                SchoolBranchId = request.SchoolBranchId,
                Date = request.Date,
                FromTime = request.FromTime,
                ToTime = request.ToTime,
                Reason = request.Reason,
                Attachments = attachments,
                Status = RequestStatus.Pending
            };

            await _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>().AddAsync(leaveRequest);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}