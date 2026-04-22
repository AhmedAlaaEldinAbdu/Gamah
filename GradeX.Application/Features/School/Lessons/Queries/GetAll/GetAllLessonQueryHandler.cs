using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetAll
{
    public class GetAllLessonQueryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAlLessonQuery, ResponseResult<GetAllLessonsDto>>
    {
        public async Task<ResponseResult<GetAllLessonsDto>> Handle(GetAlLessonQuery request, CancellationToken cancellationToken)
        {
            var Lessons = _unitOfWork
               .Repository<Domain.Entities.School.Lesson.Lessons>()
               .GetAllAsTracking( l =>
               l.SchoolBranchesId==request.SchoolBranchesId &&
                (!request.ClassroomId.HasValue || l.ClassroomId == request.ClassroomId.Value) &&
                (!request.GradeId.HasValue || l.GradeId == request.GradeId.Value) 
                )
                .Select(x => new LessonDto
                {
                    Id = x.Id,
                    SchoolBranchesId = x.SchoolBranchesId,
                    Date = x.Date.Value,
                    StartTime = x.StartTime.Value,
                    EndTime = x.EndTime.Value,
                    MaterialId = x.Material.Id,
                    MaterialNameAr = x.Material.Name,
                    MaterialNameEn = x.Material.NameEn,
                    BookId = x.BookId,
                    BookName = x.Book != null ? x.Book.Name : null,
                    TeacherId = x.TeacherId,
                    TeacherName = x.Teacher.User.FullName,
                    GradeId = x.GradeId.Value,
                    GradeNameAr = x.Grade.NameAr,
                    GradeNameEn = x.Grade.NameEn,
                    ClassroomId = x.ClassroomId.Value,
                    ClassroomNameAr = x.Classroom.Name,
                    ClassroomNameEn = x.Classroom.NameEn,
                    ClassworkFromPage = x.ClassworkFromPage,
                    ClassworkToPage = x.ClassworkToPage,
                    HomeworkDescription = x.HomeworkDescription,
                    HomeworkFromPage = x.HomeworkFromPage,
                    HomeworkToPage = x.HomeworkToPage,
                    HomeworkName = x.HomeworkName,
                    BookNote = x.BookNote,
                    ClassworkNote = x.ClassworkNote,
                    IsHomeworkForAllStudents = x.IsHomeworkForAllStudents,
                     

                }).ToList();

            var result = new GetAllLessonsDto
            {
                Lessons = Lessons
            };

            return ResponseResult<GetAllLessonsDto>.Success(result, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }
}
