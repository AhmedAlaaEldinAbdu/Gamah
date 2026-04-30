

using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Features.Student.Attendance.Dto;
using System;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GradeX.Application.Features.Student.Attendance.Command.CreateListMobile
{
    public class CreateStudentAttendanceListMobileHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<CreateStudentAttendanceListMobileCommand, TeacherResponseResult<CreateStudentAttendanceListResponse>>
    {
        public async Task<TeacherResponseResult<CreateStudentAttendanceListResponse>> Handle(
    CreateStudentAttendanceListMobileCommand request,
    CancellationToken cancellationToken)
        {
            var list = new List<Domain.Entities.Attendance.Attendance>();

            var date = request.Request.Date.Date;
            var day = (Days)((int)date.DayOfWeek + 1);

            #region Get Students

            var students = _unitOfWork.Repository<Domain.Entities.Students.Student>()
                .GetAllAsTracking(x =>
                    !x.IsDeleted &&
                    request.Request.StudentIds.Contains(x.Id))
                .ToList();

            if (!students.Any())
                throw new NotFoundException(_localizer["STUDENT_NOT_FOUND"]);

            #endregion

            #region Get Calendar

            var schoolBranchId = students.First().SchoolBrancheId;
            var gradeId = students.First().GradeId;

            var calendar = _unitOfWork.Repository<AcademicCalendar>()
                .GetAllAsTracking(x =>
                    x.SchoolBrancheId == schoolBranchId &&
                    x.GradeId == gradeId &&
                    date >= x.StudyStartDate &&
                    date <= x.StudyEndDate)
                .FirstOrDefault();

            if (calendar == null)
                throw new NotFoundException(_localizer["AcademicCalendarNotFound"]);

            #endregion

            #region Get Day Schedule

            var daySchedule = calendar.DaySchedules
                .FirstOrDefault(x => x.Days.Any(d => d.Day == day));

            if (daySchedule == null)
                throw new NotFoundException(_localizer["NoScheduleForThisDay"]);

            var officialStart = daySchedule.DayStartTime;
            var officialEnd = daySchedule.DayEndTime;

            #endregion

            #region Existing Attendance (منع التكرار)

            var existingStudentIds = _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
              .GetAllAsNoTracking(x =>
                  x.StudentId.HasValue &&
                  request.Request.StudentIds.Contains(x.StudentId.Value) &&
                  x.Date == date)
              .Select(x => x.StudentId.Value)
              .ToHashSet();

            #endregion

            #region Validation Delay

            var delay = request.Request.DelayTime ?? TimeSpan.Zero;

            if (request.Request.Status == AttendanceStatus.Late)
            {
                if (delay <= TimeSpan.Zero)
                    throw new NotFoundException(_localizer["DelayTimeRequired"]);

                var maxAllowed = officialEnd - officialStart;

                if (delay > maxAllowed)
                    throw new NotFoundException(_localizer["Delayexceedsschooldayduration"]);
            }

            #endregion

            #region Create Attendance

            foreach (var student in students)
            {
                if (existingStudentIds.Contains(student.Id))
                    continue;

                var attend = new Domain.Entities.Attendance.Attendance()
                {
                    StudentId = student.Id,
                    Date = date,
                    Status = request.Request.Status,
                    DelayTime = request.Request.Status == AttendanceStatus.Late ? delay : null
                };

                if (request.Request.Status == AttendanceStatus.Present)
                {
                    attend.CheckInTime = officialStart;
                    attend.CheckOutTime = officialEnd;
                }
                else if (request.Request.Status == AttendanceStatus.Late)
                {
                    var checkIn = officialStart + delay;

                    // 🛑 حماية من overflow
                    if (checkIn.TotalHours >= 24)
                        throw new NotFoundException(_localizer["CheckInTimeexceedsSQLtimelimit"]);

                    attend.CheckInTime = checkIn;
                    attend.CheckOutTime = officialEnd;
                }
                else if (request.Request.Status == AttendanceStatus.Absent)
                {
                    attend.CheckInTime = null;
                    attend.CheckOutTime = null;
                }

                list.Add(attend);
            }

            #endregion

            #region Save

            if (list.Any())
            {
                await _unitOfWork.Repository<Domain.Entities.Attendance.Attendance>()
                    .AddRangeAsync(list);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }

            #endregion

            return TeacherResponseResult<CreateStudentAttendanceListResponse>
                .Success(new CreateStudentAttendanceListResponse(), _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}
