using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId
{
    public class GetLessonsByTeacherIdHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage, IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetLessonsByTeacherIdQuery, TeacherResponseResult<GetLessonsByTeacherIdResponse>>
    {
        public async Task<TeacherResponseResult<GetLessonsByTeacherIdResponse>> Handle(GetLessonsByTeacherIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var date = request.Request.Date?.Date ?? DateTime.Now.Date;
            var time = request.Request.Time;
            var dayOfWeek = (Days)date.DayOfWeek;
            var response = new GetLessonsByTeacherIdResponse();
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
             .GetAllAsTracking(x => x.Id == request.TeacherId)
             .Include(x => x.TeacherAssignments)
             .FirstOrDefault();

            if (teacher == null)
            {
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);
            }

            var lessonsQuery = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
              .GetAllAsTracking(x =>
                x.TeacherId == request.TeacherId &&
                  x.SchoolBranchesId == teacher.SchoolBrancheId &&
                  x.Date.HasValue &&
                  x.Date.Value.Date == date.Date 
                  && (request.Request.GradeId == null || x.GradeId == request.Request.GradeId) &&
                  (request.Request.ClassroomId == null || x.ClassroomId == request.Request.ClassroomId)
              );
            if (time.HasValue)
            {
                lessonsQuery = lessonsQuery.Where(x =>
                    x.StartTime.HasValue &&
                    x.EndTime.HasValue &&
                    x.StartTime.Value <= time.Value &&
                    x.EndTime.Value >= time.Value
                );
            }
            var lessons = lessonsQuery
            .Select(x => new GetTeacherLessonsDto
            {
                LessonId = x.Id,

                MaterialId = x.MaterialId,
                MaterialName = lang.Localize(x.Material.Name, x.Material.NameEn),

                ClassroomId = x.ClassroomId ?? Guid.Empty,
                ClassroomName = lang.Localize(
                    x.Classroom.Name ?? "",
                    x.Classroom.NameEn ?? ""
                ),

                GradeId = x.GradeId ?? Guid.Empty,
                GradeName = lang.Localize(
                    x.Grade.NameAr ?? "",
                    x.Grade.NameEn ?? ""
                ),

                StartTime = x.StartTime,
                EndTime = x.EndTime,
                Date = x.Date,

                // الكتاب
                BookId = x.BookId,
                BookName = x.Book != null ? x.Book.Name : null,

                // عمل الصف
                ClassworkFromPage = x.ClassworkFromPage,
                ClassworkToPage = x.ClassworkToPage,

                // الواجب
                HomeworkFromPage = x.HomeworkFromPage,
                HomeworkToPage = x.HomeworkToPage,

                // هل تم التعديل
                IsEdited =

                    // الكتاب
                    x.BookId != null ||
                    !string.IsNullOrWhiteSpace(x.BookNote) ||

                    // عمل الصف
                    x.ClassworkFromPage != null ||
                    x.ClassworkToPage != null ||
                    !string.IsNullOrWhiteSpace(x.ClassworkNote) ||

                    // الواجب
                    x.HomeworkFromPage != null ||
                    x.HomeworkToPage != null ||
                    !string.IsNullOrWhiteSpace(x.HomeworkName) ||
                    !string.IsNullOrWhiteSpace(x.HomeworkDescription) ||

                    // المرفقات
                    x.Attachments.Any() ||
                    x.LessonsStudent.Any()
            })
            .ToList();
            response.Lessons.AddRange(lessons);
            #region Academic Calendar
            var gradeId = teacher.TeacherAssignments.Select(x => x.GradeId).ToList();
            var calendar = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>()
                .GetAllAsTracking(x =>
                    x.SchoolBrancheId == teacher.SchoolBrancheId &&
                   gradeId.Contains(x.GradeId ?? Guid.Empty) &&
                    date >= x.StudyStartDate.Date &&
                    date <= x.StudyEndDate.Date)
                .FirstOrDefault();

            if (calendar == null)
                return TeacherResponseResult<GetLessonsByTeacherIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);

            #endregion

            #region Day Schedule

            var daySchedule = calendar.DaySchedules
                .FirstOrDefault(x => x.Days.Any(d => d.Day == dayOfWeek));

            response.DayStartTime = daySchedule?.DayStartTime;
            response.DayEndTime = daySchedule?.DayEndTime;

            #endregion


            return TeacherResponseResult<GetLessonsByTeacherIdResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);


        }
    }
}
