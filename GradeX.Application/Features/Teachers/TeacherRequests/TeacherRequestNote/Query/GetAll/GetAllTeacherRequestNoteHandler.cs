using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Query.GetAll
{
    public class GetAllTeacherRequestNoteHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllTeacherRequestNoteQuery, ResponseResult<GetAllTeacherRequestNoteDto>>
    {
        public async Task<ResponseResult<GetAllTeacherRequestNoteDto>> Handle(GetAllTeacherRequestNoteQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var entity = _unitOfWork.Repository<Note>()
            .GetAllAsNoTracking(
                x => x.SchoolBranchesId == request.SchoolBranchId
                  && x.TeacherId != null
                  && (request.SearchTeacherName == null || x.Teacher.User.FullName.Contains(request.SearchTeacherName))
                  && (request.Date == null || x.Created.Date == request.Date.Value.Date),
                request.PageNumber, request.PageSize, ref pagination)
            .Select(m => new TeacherRequestNoteDto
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
                Note = m.note,
                CreatedAt = m.Created,
                NoteType = m.NoteType,
                SendType = m.SendType,
                Receivers = m.SendType == SendType.SelectedStudents
                ? m.NoteStudents.Select(ms => new TeacherRequestNoteReceiverDto
                {
                    ReceiverId = ms.StudentId,
                    ReceiverName = (ms.Student.FirstName ?? "") + " " +
                                   (ms.Student.SecondName ?? "") + " " +
                                   (ms.Student.ThirdName ?? "") + " " +
                                   (ms.Student.FourthName ?? "")
                }).ToList() : new List<TeacherRequestNoteReceiverDto>()
            })
            .ToList();

            var response = new GetAllTeacherRequestNoteDto
            {
                Notes = entity,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllTeacherRequestNoteDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
