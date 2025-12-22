
namespace GradeX.Application.Features.MonthlyCalendars.Commands.Create
{
    public class CreateMonthlyCalendarCommand : IRequest<ResponseResult<MonthlyCalendarDto>>
    {

        public CreateMonthlyCalendarDto Dto { get; set; }


    }
}


