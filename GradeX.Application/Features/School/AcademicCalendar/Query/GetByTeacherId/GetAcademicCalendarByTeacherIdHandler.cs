
using Azure;
using GradeX.Application.Common.Response.Exceptions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetByTeacherId
{
    public class GetAcademicCalendarByTeacherIdHandler(IUnitOfWork _unitOfWork , IStringLocalizer<SharedResource> _localizer) :
        IRequestHandler<GetAcademicCalendarByTeacherIdQuery, TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>>
    {
        public async Task<TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>> Handle(
    GetAcademicCalendarByTeacherIdQuery request,
    CancellationToken cancellationToken)
        {
            var teacher = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>()
                .GetAllAsTracking(x => x.Id == request.TeacherId)
                .Include(x => x.TeacherAssignments)
                .Include(x => x.User)
                .FirstOrDefault();

            if (teacher == null)
                throw new NotFoundException(_localizer["TEACHER_NOT_FOUND"]);

            var gradeIds = teacher.TeacherAssignments.Select(x => x.GradeId).ToList();
            var branchId = teacher.SchoolBrancheId ?? Guid.Empty;

            var calendar = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>()
                .GetAllAsTracking(x => x.SchoolBrancheId == branchId && gradeIds.Contains(x.GradeId ?? Guid.Empty))
                .Select(x => new GetAcademicCalendarByTeacherIdResponse()
                {
                    StudyEndDate = x.StudyEndDate,
                    StudyStartDate = x.StudyStartDate,
                    WeeksCount = x.WeeksCount,
                     
                    Days = x.DaySchedules
                        .Where(d => !d.IsDeleted)
                        .SelectMany(ds => ds.Days)
                        .Select(d => d.Day)
                        .Distinct()
                        .ToList()
                }).FirstOrDefault();

            if (calendar == null)
                return TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>.Success(null, _localizer["NOT_FOUND"]);

            // ✅ لو فيه فترة جاية من الريكوست
            if (request.Request.StartDate != null && request.Request.EndDate != null)
            {
                var startDate = request.Request.StartDate.Value.Date;
                var endDate = request.Request.EndDate.Value.Date;

                // ✅ هات كل الـ leaves مرة واحدة
                var leaves = _unitOfWork.Repository<Domain.Entities.Leaves.Leave>()
                    .GetAllAsNoTracking(x =>
                        !x.IsDeleted &&
                        x.LKCountryId == teacher.User.LKCountryId &&
                        x.StartDate.Date <= endDate &&
                        x.EndDate.Date >= startDate)
                    .ToList();

                // ✅ هات كل الـ attendance مرة واحدة
                var attendances = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                    .GetAllAsNoTracking(x =>
                        !x.IsDeleted &&
                        x.TeacherId == request.TeacherId &&
                        x.Date.Date >= startDate &&
                        x.Date.Date <= endDate)
                    .ToList();

                var result = new List<AttendanceStatus>();

                for (var date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    // ✅ check لو اليوم ده من ايام الشغل اصلا
                    if (calendar.Days != null && !calendar.Days.Contains((Days)date.DayOfWeek))
                        continue;

                    var statusDto = new AttendanceStatus
                    {
                        //Day = (Days)date.DayOfWeek,
                        Date = date,
                    };

                    // ✅ check leave
                    var leave = leaves.FirstOrDefault(l =>
                        l.StartDate.Date <= date &&
                        l.EndDate.Date >= date);

                    if (leave != null)
                    {
                        statusDto.Status = TeacherAttendStatus.Leave;
                    }
                    else
                    {
                        var attendance = attendances.FirstOrDefault(a =>
                            a.Date.Date == date);

                        if (attendance != null)
                            statusDto.Status = (TeacherAttendStatus)attendance.Status;
                        else
                            statusDto.Status = null;
                    }

                    result.Add(statusDto);
                }

                calendar.AttendanceStatusDto = result;
            }

            return TeacherResponseResult<GetAcademicCalendarByTeacherIdResponse>
                .Success(calendar, _localizer["RETRIVED_SUCCESSFULLY"]);
        }
    }
}
