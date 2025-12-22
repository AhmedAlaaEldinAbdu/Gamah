
namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetById
{
    public class GetMonthlyCalendarByIdQuery : IRequest<ResponseResult<MonthlyCalendarDto>>
    {
        public Guid Id { get; set; }
    }
}