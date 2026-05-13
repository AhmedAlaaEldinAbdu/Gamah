using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;
using Microsoft.EntityFrameworkCore;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetById
{
    public class GetAcademicCalendarByIdHandler(IUnitOfWork _unitOfWork)
        : IRequestHandler<GetAcademicCalendarByIdQuery, ResponseResult<AcademicCalendarDto>>
    {
        public async Task<ResponseResult<AcademicCalendarDto>> Handle(
            GetAcademicCalendarByIdQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork
                .Repository<Domain.Entities.School.AcademicCalendar>()
                .GetAllAsNoTracking(x => x.Id == request.Id)
                .AsSplitQuery()
                .Select(c => new AcademicCalendarDto
                {
                    Id = c.Id,

                    SchoolBrancheId = c.SchoolBrancheId,

                    SchoolBrancheNameAr =
                        c.SchoolBranches.School.NameAr ?? "",

                    SchoolBrancheNameEn =
                        c.SchoolBranches.School.NameEn ?? "",

                    StudyEndDate = c.StudyEndDate,
                    StudyStartDate = c.StudyStartDate,
                    LessonDuration = c.LessonDuration,
                    WeeksCount = c.WeeksCount,

                    GradeId = c.GradeId,

                    GradeNameAr = c.Grade.NameAr ?? "",
                    GradeNameEn = c.Grade.NameEn ?? "",

                    DaySchedules = c.DaySchedules
                        .Where(x => !x.IsDeleted)
                        .Select(d => new AcademicDayScheduleDto
                        {
                            Id = d.Id,
                            DayEndTime = d.DayEndTime,
                            DayStartTime = d.DayStartTime,

                            Days = d.Days
                                .Select(x => x.Day)
                                .ToList(),
                        })
                        .ToList(),

                    Assemblies = c.Assemblies
                        .Where(x => !x.IsDeleted)
                        .Select(a => new AcademicTimePeriodDto
                        {
                            Id = a.Id,
                            StartTime = a.StartTime,
                            EndTime = a.EndTime,
                            TimePeriodScope = a.TimePeriodScope,

                            Days = a.Days
                                .Select(x => x.Day)
                                .ToList()
                        })
                        .ToList(),

                    Breakfasts = c.Breakfasts
                        .Where(x => !x.IsDeleted)
                        .Select(b => new AcademicTimePeriodDto
                        {
                            Id = b.Id,
                            StartTime = b.StartTime,
                            EndTime = b.EndTime,
                            TimePeriodScope = b.TimePeriodScope,

                            Days = b.Days
                                .Select(x => x.Day)
                                .ToList()
                        })
                        .ToList(),

                    Breaks = c.Breaks
                        .Where(x => !x.IsDeleted)
                        .Select(b => new AcademicTimePeriodDto
                        {
                            Id = b.Id,
                            StartTime = b.StartTime,
                            EndTime = b.EndTime,
                            TimePeriodScope = b.TimePeriodScope,

                            Days = b.Days
                                .Select(x => x.Day)
                                .ToList()
                        })
                        .ToList(),
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (entity == null)
            {
                return ResponseResult<AcademicCalendarDto>
                    .Error("ACADEMIC_CALENDAR_NOT_FOUND");
            }

            return ResponseResult<AcademicCalendarDto>
                .Success(entity, "RETRIEVED_SUCCESSFULLY");
        }
    }
}