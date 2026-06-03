using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Query.GetAll
{
    public class GetAllTeacherRequestMessageHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTeacherRequestMessageQuery, ResponseResult<GetAllTeacherRequestMessageDto>>
    {
        public async Task<ResponseResult<GetAllTeacherRequestMessageDto>> Handle(
            GetAllTeacherRequestMessageQuery request,
            CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var entity = _unitOfWork.Repository<Message>()
            .GetAllAsNoTracking(
                x => x.SchoolBranchesId == request.SchoolBranchId
                  && x.TeacherId != null
                  && (request.SearchTeacherName == null || x.Teacher.User.FullName.Contains(request.SearchTeacherName))
                  && (request.Date == null || x.Created.Date == request.Date.Value.Date),
                request.PageNumber, request.PageSize, ref pagination)
            .Select(m => new TeacherRequestMessageDto
            {
                Id = m.Id,
                TeacherId = m.TeacherId ?? Guid.Empty,
                TeacherName = m.Teacher.User.FullName,
                SchoolBranchId = m.SchoolBranchesId.Value,
                SchoolBranchNameAr = m.SchoolBranches.School.NameAr,
                SchoolBranchNameEn = m.SchoolBranches.School.NameEn,
                ClassroomId = m.ClassroomId ?? Guid.Empty,
                ClassroomNameAr = m.Classroom.Name ?? null,
                ClassroomNameEn = m.Classroom.NameEn ?? null,
                GradeId = m.GradeId ?? null,
                GradeNameAr = m.Grade.NameAr ?? null,
                GradeNameEn = m.Grade.NameEn ?? null,
                Message = m.message,
                CreatedAt = m.Created,
                SendType = m.SendType,
                Receivers = m.SendType == SendType.SelectedStudents
                ? m.MessageStudents.Select(ms => new TeacherRequestMessageReceiverDto
                {
                    ReceiverId = ms.StudentId,
                    ReceiverName = (ms.Student.FirstName ?? "") + " " +
                                   (ms.Student.SecondName ?? "") + " " +
                                   (ms.Student.ThirdName ?? "") + " " +
                                   (ms.Student.FourthName ?? "")
                }).ToList() : new List<TeacherRequestMessageReceiverDto>()
            })
            .ToList();

            var response = new GetAllTeacherRequestMessageDto
            {
                TeacherRequestMessages = entity,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTeacherRequestMessageDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}