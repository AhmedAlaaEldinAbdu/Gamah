

using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetById;
using GradeX.Application.Features.School.TuitionFees.Dto;

namespace GradeX.Application.Features.School.AcademicCalendar.Command.Create
{
    public class CreateAcademicCalendarHandler(IUnitOfWork _unitOfWork , IMediator _mediator) : IRequestHandler<CreateAcademicCalendarCommand, ResponseResult<AcademicCalendarDto>>
    {
        public async Task<ResponseResult<AcademicCalendarDto>> Handle(CreateAcademicCalendarCommand request, CancellationToken cancellationToken)
        {

            var branch = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => x.Id == request.Request.SchoolBrancheId).FirstOrDefault();
            if (branch == null)
            {
                return ResponseResult<AcademicCalendarDto>.Error("SchoolBrancheNotFound");
            }

            var academicCalender = new Domain.Entities.School.AcademicCalendar();

            academicCalender.SchoolBrancheId = request.Request.SchoolBrancheId;
            academicCalender.StudyStartDate = request.Request.StudyStartDate;
            academicCalender.StudyEndDate = request.Request.StudyEndDate;
            academicCalender.WeeksCount = request.Request.WeeksCount;
            academicCalender.LessonDuration = request.Request.LessonDuration;
            if (request.Request.LKSchoolStageIds != null)
            {
                foreach (var stage in request.Request.LKSchoolStageIds)
                {
                    var lkStage = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKSchoolStage>().GetAllAsNoTracking(x => x.Id == stage).FirstOrDefault();
                    if (lkStage == null)
                    {
                        return ResponseResult<AcademicCalendarDto>.Error($"LKSchoolStageNotFound{stage}");
                    }

                    academicCalender.Stages.Add(new Domain.Entities.School.AcademicCalendarStage()
                    {
                        LKSchoolStageId = stage,
                    });
                }
            }
            // مواعيد اليوم الدراسي
            if (request.Request.DaySchedules != null)
            {
                foreach (var daySchedule in request.Request.DaySchedules)
                {
                    var entity = new Domain.Entities.School.AcademicDaySchedule()
                    {

                        DayEndTime = daySchedule.DayEndTime,
                        DayStartTime = daySchedule.DayStartTime,

                    };
                    foreach (var day in daySchedule.Days)
                    {
                        entity.Days.Add(new Domain.Entities.School.AcademicDayScheduleDay()
                        {
                            Day = day,
                        });
                    }
                    academicCalender.DaySchedules.Add(entity);
                }

            }

            // ااضافه مواعيد الراحه
            if (request.Request.Breaks != null)
                {
                    foreach (var breaks in request.Request.Breaks)
                    {
                        var entity = new Domain.Entities.School.AcademicBreak()
                        {
                            TimePeriodScope = breaks.TimePeriodScope,
                            EndTime = breaks.EndTime,
                            StartTime = breaks.StartTime,

                        };
                        if(entity.TimePeriodScope == TimePeriodScope.SpecificDays && breaks.Days != null)
                        {
                            foreach (var day in breaks.Days)
                            {
                                var breakDay = new Domain.Entities.School.AcademicBreakDay()
                                {
                                    Day = day,

                                };
                                entity.Days.Add(breakDay);
                            }
                        }
                        academicCalender.Breaks.Add(entity);

                     }

                }

            // الفطور
            if (request.Request.Assemblies != null)
            {
                foreach (var assembley in request.Request.Assemblies)
                {
                    var entity = new Domain.Entities.School.AcademicAssembly()
                    {
                        TimePeriodScope = assembley.TimePeriodScope,
                        EndTime = assembley.EndTime,
                        StartTime = assembley.StartTime,

                    };
                    if (entity.TimePeriodScope == TimePeriodScope.SpecificDays && assembley.Days != null)
                    {
                        foreach (var day in assembley.Days)
                        {
                            var breakDay = new Domain.Entities.School.AcademicAssemblyDay()
                            {
                                Day = day,

                            };
                            entity.Days.Add(breakDay);
                        }
                    }
                    academicCalender.Assemblies.Add(entity);

                }

            }
            // الفطور
            if (request.Request.Breakfasts != null)
            {
                foreach (var breakfast in request.Request.Breakfasts)
                {
                    var entity = new Domain.Entities.School.AcademicBreakfast()
                    {
                        TimePeriodScope = breakfast.TimePeriodScope,
                        EndTime = breakfast.EndTime,
                        StartTime = breakfast.StartTime,

                    };
                    if (entity.TimePeriodScope == TimePeriodScope.SpecificDays && breakfast.Days != null)
                    {
                        foreach (var day in breakfast.Days)
                        {
                            var breakDay = new Domain.Entities.School.AcademicBreakfastDay()
                            {
                                Day = day,

                            };
                            entity.Days.Add(breakDay);
                        }
                    }
                    academicCalender.Breakfasts.Add(entity);

                }

            }

            await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().AddAsync(academicCalender);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            var result = await _mediator.Send(new GetAcademicCalendarByIdQuery(academicCalender.Id));
            return ResponseResult<AcademicCalendarDto>.Success(result.Data, "ADDED_SUCCESSFULY");

        }
    }
}
