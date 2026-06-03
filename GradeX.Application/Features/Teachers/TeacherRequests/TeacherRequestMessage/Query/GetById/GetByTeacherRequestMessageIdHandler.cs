using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestMessage.Query.GetById
{
    public class GetByTeacherRequestMessageIdHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetByTeacherRequestMessageIdQuery, ResponseResult<TeacherRequestMessageDto>>
    {
        public async Task<ResponseResult<TeacherRequestMessageDto>> Handle(
            GetByTeacherRequestMessageIdQuery request,
            CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Message>()
                .GetAllAsNoTracking(x => x.Id == request.Id)
                .Select(m => new TeacherRequestMessageDto
                {
                    Id = m.Id,
                    SchoolBranchId = m.SchoolBranchesId ?? Guid.Empty,
                    SchoolBranchNameAr = m.SchoolBranches.School.NameAr,
                    SchoolBranchNameEn = m.SchoolBranches.School.NameEn,
                    TeacherId = m.TeacherId ?? Guid.Empty,
                    TeacherName = m.Teacher.User.FullName,
                    GradeId = m.GradeId ?? null,
                    GradeNameAr = m.Grade.NameAr ?? null,
                    GradeNameEn = m.Grade.NameEn ?? null,
                    ClassroomId = m.ClassroomId ?? null,
                    ClassroomNameAr = m.Classroom.Name ?? null,
                    ClassroomNameEn = m.Classroom.NameEn ?? null,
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
                .FirstOrDefault();

            if (entity is null)
                return ResponseResult<TeacherRequestMessageDto>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<TeacherRequestMessageDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}