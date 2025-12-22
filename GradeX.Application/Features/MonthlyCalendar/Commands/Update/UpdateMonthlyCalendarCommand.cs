
namespace GradeX.Application.Features.MonthlyCalendars.Commands.Update
{
    public class UpdateMonthlyCalendarCommand : IRequest<ResponseResult<MonthlyCalendarDto>>
    {
        public Guid Id { get; set; }

        public CreateMonthlyCalendarDto Dto { get; set; }

    }
}