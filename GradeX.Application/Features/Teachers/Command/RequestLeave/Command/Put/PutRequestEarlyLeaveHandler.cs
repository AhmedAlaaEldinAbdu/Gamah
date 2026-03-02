using GradeX.Application.Common.Response.Exceptions;
using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork,
        IUploadService _uploadService,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<PutRequestEarlyLeaveCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(
            PutRequestEarlyLeaveCommand request,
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

            var entity = await _unitOfWork.Repository<RequestEarlyLeave>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                throw new NotFoundException(_localizer["REQUEST_NOT_FOUND"]);

            entity.TeacherId = request.TeacherId;
            entity.AttendanceId = attendance.Id;
            entity.SchoolBranchId = request.SchoolBranchId;
            entity.Date = request.Date;
            entity.FromTime = request.FromTime;
            entity.ToTime = request.ToTime;
            entity.Reason = request.Reason ?? "";

            if (request.Attachment != null)
            {
                var attchRepo = _unitOfWork.Repository<Domain.Entities.Attendance.EarlyLeaveAttachment>();

                var oldAttch = attchRepo
                    .GetAllAsTracking(x => x.RequestEarlyLeaveId == entity.Id)
                    .ToList();

                await attchRepo.DeleteRangeAsync(oldAttch);

                var attachments = new List<EarlyLeaveAttachment>();

                var path = await _uploadService.UploadFileSmartAsync(
                    request.Attachment,
                    "RequestLeaves");

                attachments.Add(new EarlyLeaveAttachment
                {
                    FilePath = path,
                    FileName = request.Attachment.FileName
                });
            }


            await _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return TeacherResponseResult<bool>.Success(true, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}