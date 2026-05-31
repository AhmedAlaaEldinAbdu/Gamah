using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestEarlyLeave.Query.GetAll
{
    public class GetAllTeacherRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTeacherRequestEarlyLeaveQuery, ResponseResult<GetAllTeacherRequestEarlyLeaveDto>>
    {
        public async Task<ResponseResult<GetAllTeacherRequestEarlyLeaveDto>> Handle(GetAllTeacherRequestEarlyLeaveQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>()
                .GetAllAsNoTracking(
                x => x.SchoolBranchId == request.SchoolBranchId
                  && (request.SearchTeacherName == null || x.Teacher.User.FullName.Contains(request.SearchTeacherName))
                  && (request.RequestStatus == null || x.Status == request.RequestStatus)
                  && (request.Date == null || x.Date.Date == request.Date.Value.Date),
                request.PageNumber, request.PageSize, ref pagination)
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
                .ToList();

            var response = new GetAllTeacherRequestEarlyLeaveDto
            {
                TeacherRequestsEarlyLeaves = entity,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTeacherRequestEarlyLeaveDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
