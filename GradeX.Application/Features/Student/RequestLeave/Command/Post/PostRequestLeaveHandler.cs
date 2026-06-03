using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById;
using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostStudentRequestLeaveHandler(
        IUnitOfWork _unitOfWork,
        IUploadService _uploadService, IStringLocalizer<SharedResource> _localizer,
        IMediator _mediator)
        : IRequestHandler<PostStudentRequestLeaveCommand, ResponseResult<StudentRequestEarlyLeaveDto>>
    {
        public async Task<ResponseResult<StudentRequestEarlyLeaveDto>> Handle(
            PostStudentRequestLeaveCommand request,
            CancellationToken cancellationToken)
        {

            var today = DateTime.UtcNow.Date;

            var dto = request.Dto;

            var student = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .GetAllAsTracking(x => x.Id == dto.StudentId)
                .FirstOrDefault();

            if (student == null)
                throw new NotFoundException(_localizer["STUDENT_NOT_FOUND"]);
            // ===== Get Today Attendance =====
            var attendance = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                .GetAllAsTracking(a => a.StudentId == dto.StudentId && a.Date.Date == today)
                .FirstOrDefault();

            if (attendance == null)
                throw new NotFoundException(_localizer["ATTENDANCE_NOT_FOUND_FOR_TODAY"]);
            var attachments = new List<StudentEarlyLeaveAttachment>();

            if (dto.Attachment != null)
            {
                var path = await _uploadService.UploadFileSmartAsync(
                    dto.Attachment,
                    "RequestLeaves");

                attachments.Add(new StudentEarlyLeaveAttachment
                {
                    FilePath = path,
                    FileName = dto.Attachment.FileName,
                });
            }

            var leaveRequest = new Domain.Entities.Attendance.StudentRequestEarlyLeave
            {
                StudentId = dto.StudentId,
                AttendanceId = attendance.Id,
                SchoolBranchId = dto.SchoolBranchId,
                Date = dto.Date,
                FromTime = dto.FromTime,
                ToTime = dto.ToTime,
                Reason = dto.Reason,
                Attachments = attachments,
                Status = RequestStatus.Pending
            };

            await _unitOfWork.Repository<Domain.Entities.Attendance.StudentRequestEarlyLeave>().AddAsync(leaveRequest);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(
               new GetStudentRequestEarlyLeaveByIdQuery { Id = leaveRequest.Id },
               cancellationToken);

            return Ardalis.Result.Result.Success(result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}