using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetById
{
    public class GetLessonByIdQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetLessonByIdQuery, ResponseResult<LessonDto>>
    {
        public Task<ResponseResult<LessonDto>> Handle(GetLessonByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                .GetAllAsTracking(l => l.Id == request.Id)
                .Select(l => new LessonDto
                {
                    Id = l.Id,
                    MaterialId = l.MaterialId,
                    MaterialNameAr = l.Material.Name,
                    MaterialNameEn = l.Material.NameEn,
                    TeacherId = l.TeacherId,
                    TeacherName = l.Teacher.User.FullName,
                    BookId = l.BookId.Value,
                    BookName = l.Book != null ? l.Book.Name : null,
                    SchoolBranchesId = l.SchoolBranchesId,
                    ClassworkFromPage = l.ClassworkFromPage,
                    ClassworkToPage = l.ClassworkToPage,
                    HomeworkFromPage = l.HomeworkFromPage,
                    HomeworkToPage = l.HomeworkToPage,
                    HomeworkDescription= l.HomeworkDescription,
                    StartTime = l.StartTime.Value,
                    EndTime = l.EndTime.Value,
                    Date = l.Date.Value,
                    GradeId = l.GradeId.Value,
                    GradeNameAr = l.Grade.NameAr,
                    GradeNameEn = l.Grade.NameEn,
                    ClassroomId = l.ClassroomId.Value,
                    ClassroomNameAr = l.Classroom.Name,
                    ClassroomNameEn = l.Classroom.NameEn,
                    ClassworkNote = l.ClassworkNote,
                    BookNote = l.BookNote,
                    HomeworkName = l.HomeworkName,
                    IsHomeworkForAllStudents = l.IsHomeworkForAllStudents,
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
                return Task.FromResult(ResponseResult<LessonDto>.Error(_localizer["NOT_FOUND"]));

            return Task.FromResult(ResponseResult<LessonDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]));
        }
    }
}
