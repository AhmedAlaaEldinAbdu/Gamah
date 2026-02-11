
using GradeX.Application.Common.Response;
using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.School.Lessons.Dto;
using GradeX.Application.Features.School.Lessons.Queries.GetByTeacherId;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.School.Lessons.Queries.GetLessonsWithPreparation
{
    public class GetLessonsWithPreparationHandler(IUnitOfWork _unitOfWork , ICurrentLanguage _currentLanguage) :
        IRequestHandler<GetLessonsWithPreparationQuery, TeacherResponseResult<GetLessonsWithPreparationResponse>>
    {
        public async Task<TeacherResponseResult<GetLessonsWithPreparationResponse>> Handle(GetLessonsWithPreparationQuery request, CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;

            var date = request.Request.Date?.Date ?? DateTime.Now.Date;
            var time = request.Request.Time;
            var dayOfWeek = (Days)date.DayOfWeek;
            var response = new GetLessonsWithPreparationResponse(); 
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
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
                  x.SchoolBranchesId == teacher.SchoolBrancheId &&
                  x.Date.HasValue &&
                  x.Date.Value.Date == date.Date &&
                  (request.Request.GradeId == null || x.GradeId == request.Request.GradeId) &&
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
                .Select(x => new GetLessonsWithPreparationDto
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
            foreach (var lesson in lessons)
            {
                var preparation = _unitOfWork.Repository<Domain.Entities.School.Preparation>()
                    .GetAllAsNoTracking(x => x.SchoolBrancheId == teacher.SchoolBrancheId && x.MaterialId == lesson.MaterialId && x.PreparationDate.Date == date)
                    .Select(p=> new LessonPreparationDto()
                    {
                        BookId = p.BookId,
                        PreparationDate = p.PreparationDate,
                        Content = lang.Localize(
                            p.ContentAr,
                            p.ContentEn),
                        ToPage = p.ToPage,
                        FromPage = p.FromPage,
                        Topic = lang.Localize(
                           p.TopicAr,
                           p.TopicEn),
                        BookName = p.Book.Name ??"",
                        PreparationNumber = p.PreparationNumber,
                        Attachments = p.Attachments.Select(x=> new Preparation.Dto.PreparationAttachmentDto()
                        {
                            FileName = x.FileName,
                            FilePath = x.FilePath,
                            Id = x.Id,
                        }).ToList(),
                    })
                    .FirstOrDefault();
                lesson.Preparation = preparation;   
             }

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
                return TeacherResponseResult<GetLessonsWithPreparationResponse>.Success(response, "RETRIEVED_SUCCESSFULLY");

            #endregion

            #region Day Schedule

            var daySchedule = calendar.DaySchedules
                .FirstOrDefault(x => x.Days.Any(d => d.Day == dayOfWeek));

            response.DayStartTime = daySchedule?.DayStartTime;
            response.DayEndTime = daySchedule?.DayEndTime;

            #endregion


            return TeacherResponseResult<GetLessonsWithPreparationResponse>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }
}
