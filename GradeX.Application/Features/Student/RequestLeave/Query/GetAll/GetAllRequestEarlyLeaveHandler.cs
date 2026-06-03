using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetAll
{
    public class GetAllStudentRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork, ICurrentUser _currentUser, ICurrentLanguage _currentLanguage,
        IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetAllStudentRequestEarlyLeaveQuery, ResponseResult<GetAllStudentRequestEarlyLeaveDto>>
    {
        public async Task<ResponseResult<GetAllStudentRequestEarlyLeaveDto>> Handle(GetAllStudentRequestEarlyLeaveQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.StudentRequestEarlyLeave>()
                .GetAllAsNoTracking(
                x => x.SchoolBranchId == request.SchoolBrancheId,
                request.PageNumber, request.PageSize, ref pagination)
                .Select(r => new StudentRequestEarlyLeaveDto
                {
                    Id = r.Id,
                    StudentId = r.StudentId,
                    SchoolBranchId = r.SchoolBranchId,
                    AttendanceId = r.AttendanceId,
                    schoolName = lang.Localize(r.SchoolBranch.School.NameAr ?? "", r.SchoolBranch.School.NameEn ?? ""),
                    Reason = r.Reason ?? "",
                    Date = r.Date,
                    FromTime = r.FromTime,
                    ToTime = r.ToTime,
                    RequestStatus = r.Status,
                    Attachments = r.Attachments.Select(a => new StudentRequestEarlyLeaveAttachmentDto
                    {
                        Id = a.Id,
                        FilePath = a.FilePath,
                        FileName = a.FileName
                    }).ToList()
                })
                .ToList();

            var response = new GetAllStudentRequestEarlyLeaveDto
            {
                RequestEarlyLeaves = entity,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentRequestEarlyLeaveDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}

