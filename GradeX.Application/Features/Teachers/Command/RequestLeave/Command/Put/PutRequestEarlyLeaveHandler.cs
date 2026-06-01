using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById;
using GradeX.Domain.Entities.Attendance;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Command.Put
{
    public class PutRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork,
        IUploadService _uploadService,
        IMediator _mediator,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<PutRequestEarlyLeaveCommand, TeacherResponseResult<RequestEarlyLeaveDto>>
    {
        public async Task<TeacherResponseResult<RequestEarlyLeaveDto>> Handle(
            PutRequestEarlyLeaveCommand request,
            CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;

            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                .GetAllAsTracking(x => x.Id == request.TeacherId)
                .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            var entity = await _unitOfWork.Repository<RequestEarlyLeave>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
                throw new NotFoundException(_localizer["REQUEST_NOT_FOUND"]);

            if (entity.Status != RequestStatus.Pending)
                throw new BadRequestException(_localizer["REQUEST_ALREADY_PROCESSED"]);

            entity.TeacherId = request.TeacherId;
            entity.SchoolBranchId = request.SchoolBranchId;
            entity.Date = request.Date;
            entity.FromTime = request.FromTime;
            entity.ToTime = request.ToTime;
            entity.Reason = request.Reason ?? "";

            #region Attachment

            var attchRepo = _unitOfWork.Repository<EarlyLeaveAttachment>();

            var oldAttachment = attchRepo
                .GetAllAsTracking(x => x.RequestEarlyLeaveId == entity.Id)
                .FirstOrDefault();

            if (request.Attachment != null)
            {
                var newFilePath = await _uploadService.UploadFileSmartAsync(
                    request.Attachment,
                    "RequestLeaves");

                if (oldAttachment != null)
                {
                    // Update existing
                    oldAttachment.FilePath = newFilePath;
                    oldAttachment.FileName = request.Attachment.FileName;
                }
                else
                {
                    // Add new
                    await attchRepo.AddAsync(new EarlyLeaveAttachment
                    {
                        RequestEarlyLeaveId = entity.Id,
                        FilePath = newFilePath,
                        FileName = request.Attachment.FileName
                    });
                }
            }

            #endregion


            await _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>().UpdateAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(
                new GetRequestEarlyLeaveByIdQuery { Id = entity.Id },
                cancellationToken);

            return Ardalis.Result.Result.Success(result, _localizer["UPDATED_SUCCESSFULLY"]);
        }
    }
}