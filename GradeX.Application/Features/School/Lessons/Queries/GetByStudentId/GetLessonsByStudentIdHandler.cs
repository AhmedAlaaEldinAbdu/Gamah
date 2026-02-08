

using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;
using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByStudentId
{
    public class GetLessonsByStudentIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetLessonsByStudentIdQuery, ResponseResult<GetLessonsByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetLessonsByStudentIdResponse>> Handle(GetLessonsByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Request.Language?.ToLower() ?? "ar";
            var date = request.Request.Date?.Date ?? DateTime.Now.Date;
            var time = request.Request.Time;
            var dayOfWeek =(Days) date.DayOfWeek;
            var response = new GetLessonsByStudentIdResponse();
            var student = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsTracking(x => x.Id == request.StudentId).FirstOrDefault();
            if (student == null) 
            {
                return ResponseResult<GetLessonsByStudentIdResponse>.Error("StudentNotFound");
            }
            var lessonsQuery = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                .GetAllAsTracking(x =>
                    x.ClassroomId == student.ClassroomId &&
                    x.SchoolBranchesId == student.SchoolBrancheId &&
                    (x.IsHomeworkForAllStudents ||
                     x.LessonsStudent.Any(ls => ls.StudentId == request.StudentId)) &&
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
                .Select(x => new GetStudentLessonsDto
                {
                    LessonId = x.Id,
                    MaterialId = x.MaterialId,
                    MaterialName = lang == "en"
                        ? x.Material.NameEn ?? ""
                        : x.Material.Name ?? "",
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    Date = x.Date,
                    TeacherId = x.TeacherId,
                    TeacherName = x.Teacher.User.FullName
                })
                .ToList();

            response.Lessons.AddRange(lessons);
            #region Academic Calendar
            var gradeId = student.GradeId ?? Guid.Empty;
            var calendar = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>()
                .GetAllAsTracking(x =>
                    x.SchoolBrancheId == student.SchoolBrancheId &&
                    x.GradeId == gradeId   &&
                    date >= x.StudyStartDate.Date &&
                    date <= x.StudyEndDate.Date)
                .FirstOrDefault();

            if (calendar == null)
                return ResponseResult<GetLessonsByStudentIdResponse>.Success(response , "RETRIEVED_SUCCESSFULLY");

            #endregion

            #region Day Schedule

            var daySchedule = calendar.DaySchedules
                .FirstOrDefault(x => x.Days.Any(d => d.Day == dayOfWeek));

            response.DayStartTime = daySchedule?.DayStartTime;
            response.DayEndTime = daySchedule?.DayEndTime;

            #endregion

            #region Breaks

            response.Breaks.AddRange(
                calendar.Breaks
                    .Where(b =>
                        b.TimePeriodScope == TimePeriodScope.FixedForAllYear ||
                        b.Days.Any(d => d.Day == dayOfWeek))
                    .Select(b => new TimePeriodDto
                    {
                        StartTime = b.StartTime,
                        EndTime = b.EndTime
                    })
            );

            #endregion

            #region Assemblies

            response.Assemblies.AddRange(
                calendar.Assemblies
                    .Where(a =>
                        a.TimePeriodScope == TimePeriodScope.FixedForAllYear ||
                        a.Days.Any(d => d.Day == dayOfWeek))
                    .Select(a => new TimePeriodDto
                    {
                        StartTime = a.StartTime,
                        EndTime = a.EndTime
                    })
            );

            #endregion

            #region Breakfasts

            response.Breakfasts.AddRange(
                calendar.Breakfasts
                    .Where(f =>
                        f.TimePeriodScope == TimePeriodScope.FixedForAllYear ||
                        f.Days.Any(d => d.Day == dayOfWeek))
                    .Select(f => new TimePeriodDto
                    {
                        StartTime = f.StartTime,
                        EndTime = f.EndTime
                    })
            );

            #endregion

            return ResponseResult<GetLessonsByStudentIdResponse>.Success(response , "RETRIEVED_SUCCESSFULLY");

        }
    }
}
