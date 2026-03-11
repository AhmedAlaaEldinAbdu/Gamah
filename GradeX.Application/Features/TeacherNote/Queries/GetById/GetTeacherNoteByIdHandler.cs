
using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.TeacherNotes.Queries.GetById
{
    public class GetTeacherNoteByIdHandler(
        IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage, IStringLocalizer<SharedResource> _localizer) 
        : IRequestHandler<GetTeacherNoteByIdQuery, TeacherResponseResult<TeacherNoteDto>>
    {


        public async Task<TeacherResponseResult<TeacherNoteDto>> Handle(GetTeacherNoteByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var lang= _currentLanguage.Language;
                var entity = await _unitOfWork.Repository<Note>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new TeacherNoteDto
                            {
                                Id = x.Id,
                                ClassroomId = x.ClassroomId,
                                ClassroomName = lang.Localize(x.Classroom.Name, x.Classroom.NameEn),
                                SendType = x.SendType,
                                GradeId = x.GradeId,
                                GradeName = lang.Localize(x.Grade.NameAr, x.Grade.NameEn),
                                note = x.note,
                                NoteType = x.NoteType,
                                TeacherId = x.TeacherId,
                                TeacherName = x.Teacher.User.FullName,
                                StudentIds = x.NoteStudents.Select(x => new NoteStudentsDto
                                {
                                    Id = x.StudentId,
                                    Name = x.Student.FirstName + " " + x.Student.SecondName + " " + x.Student.ThirdName + " " + x.Student.FourthName


                                }).ToList(),
                                Attachments = x.NoteAttachments.Select(x => new NoteAtachmentsDto
                                {
                                    Id = x.Id,
                                    FileName = x.fileName,
                                    FilePath = x.fileUrl,
                                }).ToList(),

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    throw new NotFoundException(_localizer["NOT_FOUND"]);


                return TeacherResponseResult<TeacherNoteDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}