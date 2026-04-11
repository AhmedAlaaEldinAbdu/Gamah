


using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByIdMobile
{
    public class GetLessonByIdMobileHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetLessonByIdMobileQuery, TeacherResponseResult<GetLessonByIdMobileResponse>>
    {
        public async Task<TeacherResponseResult<GetLessonByIdMobileResponse>> Handle(GetLessonByIdMobileQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                .GetAllAsTracking(l => l.Id == request.Id)
                .Select(l => new GetLessonByIdMobileResponse
                {
                    Id = l.Id,
                    BookId = l.BookId.Value,
                    BookName = l.Book != null ? l.Book.Name : null,
                    SchoolBranchesId = l.SchoolBranchesId,
                    ClassworkFromPage = l.ClassworkFromPage,
                    ClassworkToPage = l.ClassworkToPage,
                    HomeworkFromPage = l.HomeworkFromPage,
                    HomeworkToPage = l.HomeworkToPage,
                    HomeworkDescriptionAr = l.HomeworkDescriptionAr,
                    HomeworkDescriptionEn = l.HomeworkDescriptionEn,
                    StartTime = l.StartTime.Value,
                    EndTime = l.EndTime.Value,
                    Date = l.Date.Value,
                    IsHomeworkForAllStudents = l.IsHomeworkForAllStudents,
                    HomeworkNote= l.HomeworkNote,
                    HomeworkName= l.HomeworkName,
                    ClassworkNote = l.ClassworkNote,
                    LessonsStudent = l.LessonsStudent.Select(ls => new LessonsStudentDto
                    {
                        Id = ls.Id,
                        StudentId = ls.StudentId
                    }).ToList(),
                    Attachments = l.Attachments != null ? l.Attachments.Select(a => new LessonsAttachmentDto
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        FileUrl = a.FileUrl
                    }).ToList() : null
                })
                .FirstOrDefault();
            if (entity == null)
                throw new NotFoundException(_localizer["NOT_FOUND"]);

            return TeacherResponseResult<GetLessonByIdMobileResponse>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
