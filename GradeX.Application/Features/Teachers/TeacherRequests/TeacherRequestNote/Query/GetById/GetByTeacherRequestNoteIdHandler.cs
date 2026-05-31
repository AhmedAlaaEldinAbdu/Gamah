using GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Dto;

namespace GradeX.Application.Features.Teachers.TeacherRequests.TeacherRequestNote.Query.GetById
{
    public class GetByTeacherRequestNoteIdHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetByTeacherRequestNoteIdQuery, ResponseResult<TeacherRequestNoteDto>>
    {
        public async Task<ResponseResult<TeacherRequestNoteDto>> Handle(
            GetByTeacherRequestNoteIdQuery request,
            CancellationToken cancellationToken)
        {
            var note = _unitOfWork.Repository<Note>()
                .GetAllAsNoTracking(x => x.Id == request.Id)
                .Select(m => new TeacherRequestNoteDto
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
                .FirstOrDefault();

            if (note is null)
                return ResponseResult<TeacherRequestNoteDto>.Error(_localizer["NOT_FOUND"]);

            return ResponseResult<TeacherRequestNoteDto>.Success(note, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}