using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Attendance;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostRequestLeaveHandler(
        IUnitOfWork _unitOfWork,
        IWebHostEnvironment _hosting)
        : IRequestHandler<PostRequestLeaveCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(
            PostRequestLeaveCommand request,
            CancellationToken cancellationToken)
        {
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
                AttendanceId = request.AttendanceId,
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