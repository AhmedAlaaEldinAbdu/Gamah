

namespace GradeX.Application.Features.MonthlyCalendars.Commands.Delete
{
    public class DeleteMonthlyCalendarCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}