

//using GradeX.Application.Features.School.AcademicCalendar.Dto.GetDto;

//namespace GradeX.Application.Features.School.AcademicCalendar.Command.Create
//{
//    public class CreateAcademicCalendarHandler(IUnitOfWork _unitOfWork) : IRequestHandler<CreateAcademicCalendarCommand, ResponseResult<AcademicCalendarDto>>
//    {
//        public async Task<ResponseResult<AcademicCalendarDto>> Handle(CreateAcademicCalendarCommand request, CancellationToken cancellationToken)
//        {
//            var list = new List<Domain.Entities.School.AcademicCalendar>();
//            foreach(var stage in request.Request.LKSchoolStageIds)
//            {
//                var academicCalender = new Domain.Entities.School.AcademicCalendar();

//                academicCalender.SchoolBrancheId = request.Request.SchoolBrancheId;
//                academicCalender.LKSchoolStageId = stage;
//                academicCalender.StudyStartDate = request.Request.StudyStartDate;
//                academicCalender.StudyEndDate = request.Request.StudyEndDate;
//                academicCalender.WeeksCount = request.Request.WeeksCount;
//                academicCalender.LessonDuration = request.Request.LessonDuration;
//                // مواعيد اليوم الدراسي
//                if (request.Request.DaySchedules != null)
//                {
//                    foreach (var daySchedule in request.Request.DaySchedules)
//                    {
                        
//                        foreach(var day in daySchedule.Days)
//                        {
//                            var entity = new Domain.Entities.School.AcademicDaySchedule()
//                            {
//                                Day = day,
//                                DayEndTime = daySchedule.DayEndTime,
//                                DayStartTime = daySchedule.DayStartTime,
                                
//                            };
//                            academicCalender.DaySchedules.Add(entity);
//                        }
//                    }
                    
//                }
//                // ااضافه مواعيد الراحه
//                if (request.Request.Breaks != null)
//                {
//                    foreach (var breaks in request.Request.Breaks)
//                    {
//                        var entity = new Domain.Entities.School.AcademicBreak()
//                        {
//                            IsFixedForAllYear = breaks.IsFixedForAllYear,
                           
//                        };
//                        if(entity.IsFixedForAllYear)
//                        {
//                            entity.StartTime = breaks.StartTime;
//                            entity.EndTime = breaks.EndTime;
//                        }
//                        if(!entity.IsFixedForAllYear && breaks.Days != null)
//                        {
//                            foreach (var day in breaks.Days.Select(x=> x.Day))
//                            {
//                                var breakDay = new Domain.Entities.School.AcademicBreakDay()
//                                {
//                                    Day = day,
//                                    DayEndTime = daySchedule.DayEndTime,
//                                    DayStartTime = daySchedule.DayStartTime,

//                                };
//                                academicCalender.DaySchedules.Add(entity);
//                            }
//                        }
                        
//                    }

//                }

//                list.Add(academicCalender);
//            }
           
//           await _unitOfWork.Repository<Domain.Entities.School.AcademicCalendar>().AddRangeAsync(list);
//            _unitOfWork.SaveChanges();
//            _unitOfWork.Commit();
//        }
//    }
//}
