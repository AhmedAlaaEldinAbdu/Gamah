
namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetAll
{
    public class GetAllMonthlyCalendarsQuery : IRequest<ResponseResult<GetAllMonthlyCalendarDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public DateTime? Date { get; set; }


    }
}