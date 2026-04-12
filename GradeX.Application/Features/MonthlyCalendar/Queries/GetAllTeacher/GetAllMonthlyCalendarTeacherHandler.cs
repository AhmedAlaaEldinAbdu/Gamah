
using GradeX.Application.Features.MonthlyCalendars.Dtos;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetAll
{
    public class GetAllMonthlyCalendarTeacherHandler(IUnitOfWork _unitOfWork,ICurrentLanguage _currentLanguage, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllMonthlyCalendarsTeacherQuery, ResponseResult<GetAllMonthlyCalendarMobileDto>>
    {


        public async Task<ResponseResult<GetAllMonthlyCalendarMobileDto>> Handle(GetAllMonthlyCalendarsTeacherQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var lang = _currentLanguage.Language;

            var items = _unitOfWork.Repository<MonthlyCalendar>()
                .GetAll(x =>
                    x.SchoolBranchesId == request.SchoolBrancheId
                  
                        // فلتر StartDate
                    && (!request.StartDate.HasValue
                        || x.Day.Date >= request.StartDate.Value.Date)

                    // فلتر EndDate
                    && (!request.EndDate.HasValue
                        || x.Day.Date <= request.EndDate.Value.Date),


                    request.PageIndex, request.PageSize, ref pagination,orderBy:x=>x.Created,descending : true)

                      .Select(x => new MonthlyCalendarMobileDto
                      {
                          Id = x.Id,
                          Name = lang.Localize(x.NameAr,x.NameEn),
                          SchoolBranchesId = x.SchoolBranchesId,
                          StartTime = x.StartTime,
                          EndTime = x.EndTime,
                          Day = x.Day,
                          Duration = x.Duration,
                          Class = x.MonthlyCalendarClass.Select(c => new ClassCalendarMobileDto
                          {
                              Id = c.ClassroomId,
                              Name =lang.Localize( c.Classroom.Name, c.Classroom.NameEn),
                          }).ToList(),
                          Grade = x.MonthlyCalendarGrade.Select(g => new GradeCalendarMobileDto
                          {
                              Id = g.GradeId,
                              Name =lang.Localize( g.Grade.NameAr, g.Grade.NameEn),
                          }).ToList()
                      })
                        .ToList();



        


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