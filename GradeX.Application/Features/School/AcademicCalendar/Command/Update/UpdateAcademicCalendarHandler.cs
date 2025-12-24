

using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;
using GradeX.Application.Features.School.AcademicCalendar.Query.GetById;

namespace GradeX.Application.Features.School.AcademicCalendar.Command.Update
{
    public class UpdateAcademicCalendarHandler(IUnitOfWork _unitOfWork, IMediator _mediator) :
        IRequestHandler<UpdateAcademicCalendarCommand, ResponseResult<AcademicCalendarDto>>
    {
        public async Task<ResponseResult<AcademicCalendarDto>> Handle(UpdateAcademicCalendarCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<AcademicCalendarDto>.Error("NOT_FOUND");


            var branch = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => x.Id == request.Request.SchoolBrancheId).FirstOrDefault();
            if (branch == null)
            {
                return ResponseResult<AcademicCalendarDto>.Error("SchoolBrancheNotFound");
            }

            entity.SchoolBrancheId = request.Request.SchoolBrancheId;
            entity.StudyStartDate = request.Request.StudyStartDate;
            entity.StudyEndDate = request.Request.StudyEndDate;
            entity.WeeksCount = request.Request.WeeksCount;
            entity.LessonDuration = request.Request.LessonDuration;
            #region remove lists
            
            entity.Breakfasts.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.Stages.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.Breaks.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.Assemblies.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.DaySchedules.ToList().ForEach(entity => entity.IsDeleted = true);
            #endregion
            #region Add Lists
            // المراحل الدراسيه
            if (request.Request.LKSchoolStageIds != null)
            {
                foreach (var stage in request.Request.LKSchoolStageIds)
                {
                    var lkStage = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKSchoolStage>().GetAllAsNoTracking(x => x.Id == stage).FirstOrDefault();
                    if (lkStage == null)
                    {
                        return ResponseResult<AcademicCalendarDto>.Error($"LKSchoolStageNotFound{stage}");
                    }

                    entity.Stages.Add(new Domain.Entities.School.AcademicCalendarStage()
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
                    var schedule = new Domain.Entities.School.AcademicDaySchedule()
                    {

                        DayEndTime = daySchedule.DayEndTime,
                        DayStartTime = daySchedule.DayStartTime,

                    };
                    foreach (var day in daySchedule.Days)
                    {
                        schedule.Days.Add(new Domain.Entities.School.AcademicDayScheduleDay()
                        {
                            Day = day,
                        });
                    }
                    entity.DaySchedules.Add(schedule);
                }

            }

            // ااضافه مواعيد الراحه
            if (request.Request.Breaks != null)
            {
                foreach (var breaks in request.Request.Breaks)
                {
                    var academicBreak = new Domain.Entities.School.AcademicBreak()
                    {
                        TimePeriodScope = breaks.TimePeriodScope,
                        EndTime = breaks.EndTime,
                        StartTime = breaks.StartTime,

                    };
                    if (academicBreak.TimePeriodScope == TimePeriodScope.SpecificDays && breaks.Days != null)
                    {
                        foreach (var day in breaks.Days)
                        {
                            var breakDay = new Domain.Entities.School.AcademicBreakDay()
                            {
                                Day = day,

                            };
                            academicBreak.Days.Add(breakDay);
                        }
                    }
                    entity.Breaks.Add(academicBreak);

                }

            }

            // الفطور
            if (request.Request.Assemblies != null)
            {
                foreach (var assembley in request.Request.Assemblies)
                {
                    var academicAssembly = new Domain.Entities.School.AcademicAssembly()
                    {
                        TimePeriodScope = assembley.TimePeriodScope,
                        EndTime = assembley.EndTime,
                        StartTime = assembley.StartTime,

                    };
                    if (academicAssembly.TimePeriodScope == TimePeriodScope.SpecificDays && assembley.Days != null)
                    {
                        foreach (var day in assembley.Days)
                        {
                            var breakDay = new Domain.Entities.School.AcademicAssemblyDay()
                            {
                                Day = day,

                            };
                            academicAssembly.Days.Add(breakDay);
                        }
                    }
                    entity.Assemblies.Add(academicAssembly);

                }

            }
            // الفطور
            if (request.Request.Breakfasts != null)
            {
                foreach (var breakfast in request.Request.Breakfasts)
                {
                    var academicBreakfast = new Domain.Entities.School.AcademicBreakfast()
                    {
                        TimePeriodScope = breakfast.TimePeriodScope,
                        EndTime = breakfast.EndTime,
                        StartTime = breakfast.StartTime,

                    };
                    if (academicBreakfast.TimePeriodScope == TimePeriodScope.SpecificDays && breakfast.Days != null)
                    {
                        foreach (var day in breakfast.Days)
                        {
                            var breakDay = new Domain.Entities.School.AcademicBreakfastDay()
                            {
                                Day = day,

                            };
                            academicBreakfast.Days.Add(breakDay);
                        }
                    }
                    entity.Breakfasts.Add(academicBreakfast);

                }

            }
            #endregion
            await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            var result = await _mediator.Send(new GetAcademicCalendarByIdQuery(entity.Id));
            return ResponseResult<AcademicCalendarDto>.Success(result.Data, "UPDATED_SUCCESSFULLY");
        }
    }
}
