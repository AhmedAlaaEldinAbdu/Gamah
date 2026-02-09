
using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;
using Rega.Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.TeacherNotes.Queries.GetAll
{
    public class GetAllTeacherNoteHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage,ICurrentUser _currentUser) : IRequestHandler<GetAllTeacherNotesQuery, TeacherResponseResult<GetAllTeacherNoteDto>>
    {


        public async Task<TeacherResponseResult<GetAllTeacherNoteDto>> Handle(GetAllTeacherNotesQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var UserId = _currentUser.Id.ToString();
            var lang = _currentLanguage.Language;
            var items = _unitOfWork.Repository<Note>()
                       .GetAllAsTracking(x=>x.Teacher.UserId== UserId, request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new TeacherNoteDto
                      {
                          Id = x.Id,
                          ClassroomId= x.ClassroomId,
                          ClassroomName=lang.Localize( x.Classroom.Name,x.Classroom.NameEn),
                          SendType= x.SendType,
                          GradeId= x.GradeId,
                          GradeName=lang.Localize( x.Grade.NameAr,x.Grade.NameEn),
                          note=x.note,
                          NoteType= x.NoteType,
                          TeacherId= x.TeacherId,
                          TeacherName=x.Teacher.User.FullName,
                          StudentIds=x.NoteStudents.Select(x => new NoteStudentsDto
                          {
                              Id= x.StudentId,
                              Name=x.Student.FirstName+" "+ x.Student.SecondName+" "+ x.Student.ThirdName+" "+ x.Student.FourthName


                          }).ToList(),
                          Attachments=x.NoteAttachments.Select(x=> new NoteAtachmentsDto
                          {
                              Id= x.Id,
                              FileName=x.fileName,
                              FilePath=x.fileUrl,
                          }).ToList(),

                      })
                        .ToList();



            if (!items.Any())
                throw new NotFoundException ("NOT_FOUND");


            var response = new GetAllTeacherNoteDto
            {
                TeacherNoteDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return TeacherResponseResult<GetAllTeacherNoteDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}