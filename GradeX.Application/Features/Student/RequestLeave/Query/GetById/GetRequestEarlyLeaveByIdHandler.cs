using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;


namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetById
{
    public class GetStudentRequestEarlyLeaveByIdHandler(
        IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage,
        IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetStudentRequestEarlyLeaveByIdQuery, ResponseResult<StudentRequestEarlyLeaveDto>>
    {
        public async Task<ResponseResult<StudentRequestEarlyLeaveDto>> Handle(GetStudentRequestEarlyLeaveByIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.StudentRequestEarlyLeave>()
                .GetAllAsNoTracking(
                x => x.Id == request.Id)
                .Select(r => new StudentRequestEarlyLeaveDto
                {
                    Id = r.Id,
                    StudentId = r.StudentId ,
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
                .FirstOrDefault();

            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);


            return ResponseResult<StudentRequestEarlyLeaveDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
