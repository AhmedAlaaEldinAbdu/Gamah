using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Attendance;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostRequestLeaveHandler(
        IUnitOfWork _unitOfWork,
        IWebHostEnvironment _hosting, ICurrentUser _currentUser)
        : IRequestHandler<PostRequestLeaveCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(
            PostRequestLeaveCommand request,
            CancellationToken cancellationToken)
        {

            var today = DateTime.UtcNow.Date;
            var userId = _currentUser.Id.ToString();

            // ===== Get Teacher =====
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                .GetAllAsTracking(x => x.UserId == userId)
                .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException("TEACHER_NOT_FOUND");

            // ===== Get Today Attendance =====
            var attendance = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                .GetAllAsTracking(a => a.TeacherId == teacher.Id && a.Date == today)
                .FirstOrDefault();

            if (attendance == null)
                throw new NotFoundException("ATTENDANCE_NOT_FOUND_FOR_TODAY");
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
                TeacherId = teacher.Id,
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

            return TeacherResponseResult<bool>.Success(true, "ADDED_SUCCESSFULY");
        }
    }
}