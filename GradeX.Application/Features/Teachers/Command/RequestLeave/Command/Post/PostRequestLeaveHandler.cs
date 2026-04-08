using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById;
using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Post
{
    public class PostRequestLeaveHandler(
        IUnitOfWork _unitOfWork,
        IUploadService _uploadService, IStringLocalizer<SharedResource> _localizer,
        IMediator _mediator)
        : IRequestHandler<PostRequestLeaveCommand, TeacherResponseResult<RequestEarlyLeaveDto>>
    {
        public async Task<TeacherResponseResult<RequestEarlyLeaveDto>> Handle(
            PostRequestLeaveCommand request,
            CancellationToken cancellationToken)
        {

            var today = DateTime.UtcNow.Date;

            var dto = request.Dto;

            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                .GetAllAsTracking(x => x.Id == dto.TeacherId)
                .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            // ===== Get Today Attendance =====
            var attendance = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                .GetAllAsTracking(a => a.TeacherId == dto.TeacherId && a.Date.Date == today)
                .FirstOrDefault();

            if (attendance == null)
                throw new NotFoundException(_localizer["ATTENDANCE_NOT_FOUND_FOR_TODAY"]);
            var attachments = new List<EarlyLeaveAttachment>();

            if (dto.Attachment != null)
            {
                var path = await _uploadService.UploadFileSmartAsync(
                    dto.Attachment,
                    "RequestLeaves");

                attachments.Add(new EarlyLeaveAttachment
                {
                    FilePath = path,
                    FileName = dto.Attachment.FileName,
                });
            }

            var leaveRequest = new Domain.Entities.Attendance.RequestEarlyLeave
            {
                TeacherId = dto.TeacherId,
                AttendanceId = attendance.Id,
                SchoolBranchId = dto.SchoolBranchId,
                Date = dto.Date,
                FromTime = dto.FromTime,
                ToTime = dto.ToTime,
                Reason = dto.Reason,
                Attachments = attachments,
                Status = RequestStatus.Pending
            };

            await _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>().AddAsync(leaveRequest);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(
               new GetRequestEarlyLeaveByIdQuery { Id = leaveRequest.Id },
               cancellationToken);

            return Ardalis.Result.Result.Success(result, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}