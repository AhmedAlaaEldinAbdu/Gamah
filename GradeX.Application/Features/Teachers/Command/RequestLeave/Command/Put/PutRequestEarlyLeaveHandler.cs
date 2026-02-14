using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Attendance;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork,
        IWebHostEnvironment _hosting, ICurrentUser _currentUser)
        : IRequestHandler<PutRequestEarlyLeaveCommand, TeacherResponseResult<bool>>
    {
        public async Task<TeacherResponseResult<bool>> Handle(
            PutRequestEarlyLeaveCommand request,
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

            var entity = await _unitOfWork.Repository<RequestEarlyLeave>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                throw new NotFoundException("REQUEST_NOT_FOUND");

            entity.TeacherId = teacher.Id;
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

                var path = await Upload.UploadFileSmartAsync(
                    request.Attachment,
                    _hosting,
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

            return TeacherResponseResult<bool>.Success(true, "UPDATED_SUCCESSFULLY");
        }
    }
}