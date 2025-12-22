
namespace GradeX.Application.Features.MonthlyCalendars.Commands.Delete
{
    public class DeleteMonthlyCalendarValidator : AbstractValidator<DeleteMonthlyCalendarCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMonthlyCalendarValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("MonthlyCalendar.IdRequired");
        }
    }
}
