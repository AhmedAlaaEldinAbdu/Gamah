

using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;
using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Features.School.TuitionFees.Queries.GetById;

namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetById
{
    public class GetAcademicCalendarByIdHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAcademicCalendarByIdQuery, ResponseResult<AcademicCalendarDto>>
    {
        public async Task<ResponseResult<AcademicCalendarDto>> Handle(GetAcademicCalendarByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().GetAllAsNoTracking(x => x.Id == request.Id)
                .Select(c => new AcademicCalendarDto()
                {
                    Id = request.Id,
                    SchoolBrancheId = c.SchoolBrancheId,
                    SchoolBrancheNameAr = c.SchoolBranches.School.NameAr,
                    SchoolBrancheNameEn = c.SchoolBranches.School.NameEn,
                    StudyEndDate = c.StudyEndDate,
                    StudyStartDate = c.StudyStartDate,
                    LessonDuration = c.LessonDuration,
                    WeeksCount = c.WeeksCount,
                    LKSchoolStages = c.Stages.Select(s => new CalendarStageDto()
                    {
                        Id = s.Id,
                        LKSchoolStageId = s.LKSchoolStageId,
                        LKSchoolStageNameAr = s.LKSchoolStage.ArabicName,
                        LKSchoolStageNameEn = s.LKSchoolStage.EnglishName
                    }).ToList(),
                    DaySchedules = c.DaySchedules.Select(d => new AcademicDayScheduleDto()
                    {
                        Id = d.Id,
                        DayEndTime = d.DayEndTime,
                        DayStartTime = d.DayStartTime,
                        Days = d.Days.Select(x=> x.Day).ToList(),
                    }).ToList(),
                    Assemblies = c.Assemblies.Select(a => new AcademicTimePeriodDto()
                    {
                        Id =a.Id,
                        StartTime = a.StartTime,
                        TimePeriodScope = a.TimePeriodScope,
                        EndTime = a.EndTime,
                        Days = a.Days.Select(x=> x.Day).ToList()
                    }).ToList(),
                    Breakfasts = c.Breakfasts.Select(a => new AcademicTimePeriodDto()
                    {
                        Id = a.Id,
                        StartTime = a.StartTime,
                        TimePeriodScope = a.TimePeriodScope,
                        EndTime = a.EndTime,
                        Days = a.Days.Select(x => x.Day).ToList()
                    }).ToList(),
                    Breaks = c.Breaks.Select(a => new AcademicTimePeriodDto()
                    {
                        Id = a.Id,
                        StartTime = a.StartTime,
                        TimePeriodScope = a.TimePeriodScope,
                        EndTime = a.EndTime,
                        Days = a.Days.Select(x => x.Day).ToList()
                    }).ToList(),
                }).FirstOrDefault();

            return ResponseResult<AcademicCalendarDto>.Success(entity, "ADDED_SUCCESSFULY");
        }
    }
}
