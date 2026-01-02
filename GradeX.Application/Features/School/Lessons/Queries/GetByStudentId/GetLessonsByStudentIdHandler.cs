

using GradeX.Application.Features.School.Lessons.Dto;

namespace GradeX.Application.Features.School.Lessons.Queries.GetByStudentId
{
    public class GetLessonsByStudentIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetLessonsByStudentIdQuery, ResponseResult<GetLessonsByStudentIdResponse>>
    {
        public async Task<ResponseResult<GetLessonsByStudentIdResponse>> Handle(GetLessonsByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var lang = request.Request.Language?.ToLower() ?? "ar";
            var date = request.Request.Date ?? DateTime.Now;
            var response = new GetLessonsByStudentIdResponse();
            var student = _unitOfWork.Repository<Domain.Entities.Students.Student>().GetAllAsTracking(x => x.Id == request.StudentId).FirstOrDefault();
            if (student == null) 
            {
                return ResponseResult<GetLessonsByStudentIdResponse>.Error("StudentNotFound");
            }
            var lessons = _unitOfWork.Repository<Domain.Entities.School.Lesson.Lessons>()
                .GetAllAsTracking(x => x.GradeId == student.GradeId && x.ClassroomId == student.ClassroomId && x.SchoolBranchesId == student.SchoolBrancheId
                &&(x.Date.Value.Date ==  date.Date))

                .Select(x => new GetStudentLessonsDto()
                {
                    LessonId = x.Id,
                    MaterialId = x.MaterialId,
                    MaterialName = lang == "en" ? x.Material.NameEn ?? "" : x.Material.Name ?? "",
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    Date = x.Date,
                    TeacherId = x.TeacherId,
                    TeacherName= x.Teacher.User.FullName,

                }).ToList();

            //var academicCalendar = _unitOfWork.Repository<Domain.Entities.School.AcademicDaySchedule>()
            //    .GetAllAsTracking(x => x.AcademicCalendar.SchoolBrancheId == student.SchoolBrancheId 
            //    && student.SchoolBranches.School.SchoolStages.Select(x=> x.LKSchoolStageId).ToList().Contains(x.AcademicCalendar.LKSchoolStageId ?? Guid.Empty)
            //    && x.Days.Select(x=> x.Day).ToList().Contains((DayOfWeek)date.Day)
            //    ).FirstOrDefault();
             
            response.Lessons.AddRange(lessons);
            //response.DayStartTime = academicCalendar?.DayStartTime;
            //response.DayEndTime = academicCalendar?.DayEndTime;

            return ResponseResult<GetLessonsByStudentIdResponse>.Success(response);

        }
    }
}
