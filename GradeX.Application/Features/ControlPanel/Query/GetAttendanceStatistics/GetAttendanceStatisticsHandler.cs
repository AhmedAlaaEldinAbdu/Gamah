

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

                DateTime previousStartDate;
                DateTime previousEndDate;

                var today = DateTime.Today;

                switch (request.FilterType)
                {
                    case AttendanceFilterType.Day:

                        startDate = today;
                        endDate = today.AddDays(1);

                        previousStartDate = startDate.AddDays(-1);
                        previousEndDate = startDate;

                        break;

                    case AttendanceFilterType.Week:

                        int diff = (7 + (today.DayOfWeek - DayOfWeek.Saturday)) % 7;

                        startDate = today.AddDays(-diff).Date;

                        endDate = today.AddDays(1);

                        previousStartDate = startDate.AddDays(-7);

                        previousEndDate = startDate;

                        break;

                    case AttendanceFilterType.Month:

                        startDate = new DateTime(today.Year, today.Month, 1);

                        endDate = today.AddDays(1);

                        previousStartDate = startDate.AddMonths(-1);

                        previousEndDate = startDate;

                        break;

                    default:

                        startDate = today;

                        endDate = today.AddDays(1);

                        previousStartDate = startDate.AddDays(-1);

                        previousEndDate = startDate;

                        break;
                }

                // كل الطلاب فى المدرسة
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

                        StageNameEn = x.Grade.LKSchoolStage.EnglishName
                    })
                    .ToListAsync(cancellationToken);

                // الطلاب الحاضرين فى الفترة الحالية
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

                // الطلاب الحاضرين فى الفترة السابقة
                var previousPresentStudentIds = await _unitOfWork
                    .Repository<Domain.Entities.Attendance.Attendance>()
                    .GetAllAsTracking(x =>
                        x.StudentId != null &&
                        x.Student != null &&
                        x.Student.SchoolBrancheId == request.SchoolBranchId &&
                        x.Student.Grade != null &&
                        x.Student.Grade.LKSchoolStageId != null &&
                        x.Date >= previousStartDate &&
                        x.Date < previousEndDate &&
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

                        // النسبة الحالية
                        var presentStudentsCount = g
                            .Count(x => presentStudentIds.Contains(x.StudentId));

                        var currentPercentage =
                            totalStudents == 0
                                ? 0
                                : Math.Round(
                                    ((double)presentStudentsCount / totalStudents) * 100,
                                    2);

                        // النسبة السابقة
                        var previousPresentStudentsCount = g
                            .Count(x => previousPresentStudentIds.Contains(x.StudentId));

                        var previousPercentage =
                            totalStudents == 0
                                ? 0
                                : Math.Round(
                                    ((double)previousPresentStudentsCount / totalStudents) * 100,
                                    2);

                        // الفرق
                        var difference = Math.Round(
                            currentPercentage - previousPercentage,
                            2);

                        return new AttendanceStatisticsDto
                        {
                            StageId = g.Key.StageId,

                            StageNameAr = g.Key.StageNameAr,

                            StageNameEn = g.Key.StageNameEn,

                            TotalCount = totalStudents,

                            PresentCount = presentStudentsCount,

                            AttendancePercentage = currentPercentage,

                            ChangePercentage = Math.Abs(difference),

                            IsIncrease = difference >= 0
                        };
                    })
                    .OrderBy(x => x.StageNameAr)
                    .ToList();

                return ResponseResult<List<AttendanceStatisticsDto>>
                    .Success(result);
            }
        }
    }

