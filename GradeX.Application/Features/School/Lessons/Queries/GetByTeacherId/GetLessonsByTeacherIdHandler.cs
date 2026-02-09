using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId
{
    public class GetLessonsByTeacherIdHandler(IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage) :
        IRequestHandler<GetLessonsByTeacherIdQuery, TeacherResponseResult<GetLessonsByTeacherIdResponse>>
    {
        public async Task<TeacherResponseResult<GetLessonsByTeacherIdResponse>> Handle(GetLessonsByTeacherIdQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var date = request.Request.Date?.Date ?? DateTime.Now.Date;
            var time = request.Request.Time;
            var dayOfWeek = (Days)date.DayOfWeek;
            var response = new GetLessonsByTeacherIdResponse(); var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
             .GetAllAsTracking(x => x.Id == request.TeacherId)
             .Include(x => x.TeacherAssignments)
             .FirstOrDefault();

            if (teacher == null)
            {
                throw new NotFoundException("TEACHER_NOT_FOUND");
            }

            var lessonsQuery = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
              .GetAllAsTracking(x =>
                x.TeacherId == request.TeacherId &&
                  x.SchoolBranchesId == teacher.SchoolBrancheId  &&
                  x.Date.HasValue &&
                  x.Date.Value.Date == date.Date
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
                    MaterialName = lang.Localize(
                            x.Material.Name,
                            x.Material.NameEn),
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    Date = x.Date,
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
                return TeacherResponseResult<GetLessonsByTeacherIdResponse>.Success(response , "RETRIEVED_SUCCESSFULLY");

            #endregion

            #region Day Schedule

            var daySchedule = calendar.DaySchedules
                .FirstOrDefault(x => x.Days.Any(d => d.Day == dayOfWeek));

            response.DayStartTime = daySchedule?.DayStartTime;
            response.DayEndTime = daySchedule?.DayEndTime;

            #endregion


            return TeacherResponseResult<GetLessonsByTeacherIdResponse>.Success(response, "RETRIEVED_SUCCESSFULLY");


        }
    }
}
