using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetById
{
    public class GetTeacherRequestEarlyLeaveByIdHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetTeacherRequestEarlyLeaveByIdQuery, ResponseResult<TeacherRequestEarlyLeaveDto>>
    {
        public async Task<ResponseResult<TeacherRequestEarlyLeaveDto>> Handle(GetTeacherRequestEarlyLeaveByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>()
               .GetAllAsNoTracking(
               x => x.Id == request.Id)
               .Select(r => new TeacherRequestEarlyLeaveDto
               {
                   Id = r.Id,
                   TeacherId = r.TeacherId,
                   TeacherName = r.Teacher.User.FullName,
                   Reason = r.Reason ?? "",
                   Date = r.Date,
                   FromTime = r.FromTime,
                   ToTime = r.ToTime,
                   RequestStatus = r.Status,
                   Attachments = r.Attachments.Select(a => new TeacherRequestLeaveAttachmentDto
                   {
                       Id = a.Id,
                       FilePath = a.FilePath,
                       FileName = a.FileName
                   }).ToList()
               })
               .FirstOrDefault();

            if (entity == null)
                return ResponseResult<TeacherRequestEarlyLeaveDto>.Error(_localizer["NOT_FOUND"]);


            return ResponseResult<TeacherRequestEarlyLeaveDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
