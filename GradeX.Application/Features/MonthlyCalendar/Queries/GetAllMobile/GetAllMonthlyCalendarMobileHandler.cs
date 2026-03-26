
using GradeX.Application.Features.MonthlyCalendars.Dtos;

namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetAll
{
    public class GetAllMonthlyCalendarMobileHandler(
        IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetAllMonthlyCalendarsMoblieQuery, ResponseResult<GetAllMonthlyCalendarMobileDto>>
    {


        public async Task<ResponseResult<GetAllMonthlyCalendarMobileDto>> Handle(GetAllMonthlyCalendarsMoblieQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<MonthlyCalendar>()
                .GetAllAsTracking(x =>
                    x.SchoolBranchesId == request.SchoolBrancheId
                    && (string.IsNullOrEmpty(request.search)
                        || x.NameAr.Contains(request.search)
                        || x.NameEn.Contains(request.search))
                    && (!request.grade.HasValue
                        || x.MonthlyCalendarGrade.Any(g => g.GradeId == request.grade.Value))
                    && (!request.Date.HasValue
                        || x.Day.Date == request.Date.Value.Date)
                        // فلتر StartDate
                    && (!request.StartDate.HasValue
                        || x.Day.Date >= request.StartDate.Value.Date)

                    // فلتر EndDate
                    && (!request.EndDate.HasValue
                        || x.Day.Date <= request.EndDate.Value.Date),


                    request.PageIndex, request.PageSize, ref pagination)

                      .Select(x => new MonthlyCalendarMobileDto
                      {
                          Id = x.Id,
                          Name = lang.Localize(x.NameAr ?? "", x.NameEn ?? ""),
                          SchoolBranchesId = x.SchoolBranchesId,
                          StartTime = x.StartTime,
                          EndTime = x.EndTime,
                          Day = x.Day,
                          Duration = x.Duration,
                          Class = x.MonthlyCalendarClass.Select(c => new ClassCalendarMobileDto
                          {
                              Id = c.ClassroomId,
                              Name =lang.Localize(c.Classroom.Name ?? "", c.Classroom.NameEn ?? ""),
                          }).ToList(),
                          Grade = x.MonthlyCalendarGrade.Select(g => new GradeCalendarMobileDto
                          {
                              Id = g.GradeId,
                              Name =lang.Localize(g.Grade.NameAr ?? "", g.Grade.NameEn ?? ""),
                          }).ToList()
                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllMonthlyCalendarMobileDto>.Error(_localizer["NOT_FOUND"]);


            var response = new GetAllMonthlyCalendarMobileDto
            {
                MonthlyCalendarDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllMonthlyCalendarMobileDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}