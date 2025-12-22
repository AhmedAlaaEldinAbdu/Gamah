

namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetById
{
    public class GetMonthlyCalendarByIdValidator : AbstractValidator<GetMonthlyCalendarByIdQuery>
    {
        public GetMonthlyCalendarByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("MonthlyCalendar.IdRequired");
        }
    }
}
