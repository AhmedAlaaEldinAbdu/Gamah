

using GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics;
using GradeX.Application.Features.ControlPanel.Query.getSchoolDashboardMetrics.Dto;
using NPOI.SS.Formula.Functions;

namespace GradeX.Application.Features.ControlPanel.Query.GetAttendanceStatistics
{
    public class GetAttendanceStatisticsHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAttendanceStatisticsQuery, ResponseResult<List<AttendanceStatisticsDto>>>
    {
        public async Task<ResponseResult<List<AttendanceStatisticsDto>>> Handle(
    GetAttendanceStatisticsQuery request,
    CancellationToken cancellationToken)
        {
            DateTime startDate;
            DateTime endDate;

            var today = DateTime.Today;

            switch (request.FilterType)
            {
                case AttendanceFilterType.Day:

                    startDate = today;

                    endDate = today.AddDays(1);

                    break;

                case AttendanceFilterType.Week:

                    int diff = (7 + (today.DayOfWeek - DayOfWeek.Saturday)) % 7;

                    startDate = today.AddDays(-diff).Date;

                    endDate = today.AddDays(1);

                    break;

                case AttendanceFilterType.Month:

                    startDate = new DateTime(today.Year, today.Month, 1);

                    endDate = today.AddDays(1);

                    break;

                //case AttendanceFilterType.Term:

                //    var currentCalendar = await _unitOfWork
                //        .Repository<AcademicCalendar>()
                //        .GetAllAsTracking(x =>
                //            x.SchoolBrancheId == request.SchoolBranchId &&
                //            today >= x.StudyStartDate.Date &&
                //            today <= x.StudyEndDate.Date)
                //        .OrderBy(x => x.StudyStartDate)
                //        .FirstOrDefaultAsync(cancellationToken);

                //    if (currentCalendar == null)
                //    {
                //        return ResponseResult<List<AttendanceStatisticsDto>>
                //            .Success(new List<AttendanceStatisticsDto>());
                //    }

                //    startDate = currentCalendar.StudyStartDate.Date;

                //    endDate = today.AddDays(1);

                //    break;

                default:

                    startDate = today;

                    endDate = today.AddDays(1);

                    break;
            }

            // كل طلاب المدرسة
            var students = await _unitOfWork
                .Repository<Domain.Entities.Students.Student>()
                .GetAllAsTracking(x =>
                    x.SchoolBrancheId == request.SchoolBranchId &&
                    x.Grade != null &&
                    x.Grade.LKSchoolStageId != null)
                .Select(x => new
                {
                    StudentId = x.Id,

                    StageId = x.Grade.LKSchoolStageId.Value,

                    StageNameAr = x.Grade.LKSchoolStage.ArabicName,
                    StageNameEn = x.Grade.LKSchoolStage.EnglishName,
                })
                .ToListAsync(cancellationToken);

            // الطلاب الحاضرين فى الفترة
            var presentStudentIds = await _unitOfWork
                .Repository<Domain.Entities.Attendance.Attendance>()
                .GetAllAsTracking(x =>
                    x.StudentId != null &&
                    x.Student != null &&
                    x.Student.SchoolBrancheId == request.SchoolBranchId &&
                    x.Student.Grade != null &&
                    x.Student.Grade.LKSchoolStageId != null &&
                    x.Date >= startDate &&
                    x.Date < endDate &&
                    x.Status != AttendanceStatus.Absent)
                .Select(x => x.StudentId.Value)
                .Distinct()
                .ToHashSetAsync(cancellationToken);

            // الإحصائيات
            var result = students
                .GroupBy(x => new
                {
                    x.StageId,
                    x.StageNameAr,
                    x.StageNameEn
                })
                .Select(g =>
                {
                    var totalStudents = g.Count();

                    var presentStudentsCount = g
                        .Count(x => presentStudentIds.Contains(x.StudentId));

                    return new AttendanceStatisticsDto
                    {
                        StageId = g.Key.StageId,


                        StageNameEn = g.Key.StageNameEn,
                        StageNameAr = g.Key.StageNameAr,


                        TotalCount = totalStudents,

                        PresentCount = presentStudentsCount,

                        AttendancePercentage =
                            totalStudents == 0
                                ? 0
                                : Math.Round(
                                    ((double)presentStudentsCount / totalStudents) * 100,
                                    2)
                    };
                })
                .OrderBy(x => x.StageNameAr)
                .ToList();

            return ResponseResult<List<AttendanceStatisticsDto>>
                .Success(result);
        }
    }
}
