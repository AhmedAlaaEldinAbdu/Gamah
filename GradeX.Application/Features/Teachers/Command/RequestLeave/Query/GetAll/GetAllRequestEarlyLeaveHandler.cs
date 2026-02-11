using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Teachers.Command.RequestLeave.Query.Dto;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.Teachers.Command.RequestLeave.Query.GetAll
{
    public class GetAllRequestEarlyLeaveHandler(
        IUnitOfWork _unitOfWork, ICurrentUser _currentUser, ICurrentLanguage _currentLanguage) :
        IRequestHandler<GetAllRequestEarlyLeaveQuery, TeacherResponseResult<GetAllRequestEarlyLeaveDto>>
    {
        public async Task<TeacherResponseResult<GetAllRequestEarlyLeaveDto>> Handle(GetAllRequestEarlyLeaveQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var entity = _unitOfWork.Repository<Domain.Entities.Attendance.RequestEarlyLeave>()
                .GetAllAsNoTracking(
                x => x.Teacher.UserId == _currentUser.Id.ToString(),
                request.PageNumber, request.PageSize, ref pagination)
                .Select(r => new RequestEarlyLeaveDto
                {
                    Id = r.Id,
                    TeacherId = r.TeacherId,
                    SchoolBranchId = r.SchoolBranchId,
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
                .ToList();

            if (entity == null)
                throw new NotFoundException("NOT_FOUND");

            var response = new GetAllRequestEarlyLeaveDto
            {
                RequestEarlyLeaves = entity,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return TeacherResponseResult<GetAllRequestEarlyLeaveDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}

