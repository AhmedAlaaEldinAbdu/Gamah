
namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetById
{
    public class GetMonthlyCalendarByIdHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetMonthlyCalendarByIdQuery, ResponseResult<MonthlyCalendarDto>>
    {


        public async Task<ResponseResult<MonthlyCalendarDto>> Handle(GetMonthlyCalendarByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<MonthlyCalendar>()
                            .GetAllAsTracking(x => x.Id == request.Id)
                            .Select(x => new MonthlyCalendarDto
                            {
                                Id = x.Id,
                                NameAr=x.NameAr,
                                NameEn=x.NameEn,
                                SchoolBranchesId=x.SchoolBranchesId,
                                StartTime=x.StartTime,
                                EndTime=x.EndTime,
                                Day=x.Day,
                                Duration=x.Duration,
                                Class=x.MonthlyCalendarClass.Select(c=> new ClassCalendarDto
                                {
                                    Id=c.ClassroomId,
                                    NameAr=c.Classroom.Name,
                                    NameEn=c.Classroom.NameEn,
                                }).ToList(),
                                Grade=x.MonthlyCalendarGrade.Select(g=> new GradeCalendarDto
                                {
                                    Id=g.GradeId,
                                    NameAr=g.Grade.NameAr,
                                    NameEn=g.Grade.NameEn,
                                }).ToList()

                            })
                            .FirstOrDefaultAsync(cancellationToken);






                if (entity == null)
                    return ResponseResult<MonthlyCalendarDto>.Error(_localizer["NOT_FOUND"]);


                return ResponseResult<MonthlyCalendarDto>.Success(entity, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}