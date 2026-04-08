
namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetAll
{
    public class GetAllMonthlyCalendarHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<GetAllMonthlyCalendarsQuery, ResponseResult<GetAllMonthlyCalendarDto>>
    {


        public async Task<ResponseResult<GetAllMonthlyCalendarDto>> Handle(GetAllMonthlyCalendarsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<MonthlyCalendar>()
                .GetAllAsTracking(x =>
                    x.SchoolBranchesId == request.SchoolBrancheId
                    && (string.IsNullOrEmpty(request.search)
                        || x.NameAr.Contains(request.search)
                        || x.NameEn.Contains(request.search))
                    && (!request.grade.HasValue
                        || x.MonthlyCalendarGrade.Any(g => g.GradeId == request.grade.Value))
                    && (!request.Date.HasValue
                        || x.Day.Date == request.Date.Value.Date),
                    request.PageIndex, request.PageSize, ref pagination)

                      .Select(x => new MonthlyCalendarDto
                      {
                          Id = x.Id,
                          NameAr = x.NameAr,
                          NameEn = x.NameEn,
                          SchoolBranchesId = x.SchoolBranchesId,
                          StartTime = x.StartTime,
                          EndTime = x.EndTime,
                          Day = x.Day,
                          Duration = x.Duration,
                          Class = x.MonthlyCalendarClass.Select(c => new ClassCalendarDto
                          {
                              Id = c.ClassroomId,
                              NameAr = c.Classroom.Name,
                              NameEn = c.Classroom.NameEn,
                          }).ToList(),
                          Grade = x.MonthlyCalendarGrade.Select(g => new GradeCalendarDto
                          {
                              Id = g.GradeId,
                              NameAr = g.Grade.NameAr,
                              NameEn = g.Grade.NameEn,
                          }).ToList()
                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllMonthlyCalendarDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllMonthlyCalendarDto
            {
                MonthlyCalendarDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllMonthlyCalendarDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}