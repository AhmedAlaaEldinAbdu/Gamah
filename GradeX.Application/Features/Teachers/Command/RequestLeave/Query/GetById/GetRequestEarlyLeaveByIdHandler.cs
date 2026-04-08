using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;


namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById
{
    public class GetRequestEarlyLeaveByIdHandler(
        IUnitOfWork _unitOfWork, ICurrentUser _currentUser, ICurrentLanguage _currentLanguage,
        IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetRequestEarlyLeaveByIdQuery, TeacherResponseResult<RequestEarlyLeaveDto>>
    {
        public async Task<TeacherResponseResult<RequestEarlyLeaveDto>> Handle(GetRequestEarlyLeaveByIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>()
                .GetAllAsNoTracking(
                x => x.Id == request.Id)
                .Select(r => new RequestEarlyLeaveDto
                {
                    Id = r.Id,
                    TeacherId = r.TeacherId,
                    SchoolBranchId = r.SchoolBranchId,
                    AttendanceId = r.AttendanceId,
                    schoolName = lang.Localize(r.SchoolBranch.School.NameAr ?? "", r.SchoolBranch.School.NameEn ?? ""),
                    Reason = r.Reason ?? "",
                    Date = r.Date,
                    FromTime = r.FromTime,
                    ToTime = r.ToTime,
                    RequestStatus = r.Status,
                    Attachments = r.Attachments.Select(a => new RequestEarlyLeaveAttachmentDto
                    {
                        Id = a.Id,
                        FilePath = a.FilePath,
                        FileName = a.FileName
                    }).ToList()
                })
                .FirstOrDefault();

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);


            return TeacherResponseResult<RequestEarlyLeaveDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
