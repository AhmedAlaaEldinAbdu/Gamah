
namespace GradeX.Application.Features.MonthlyCalendars.Commands.Update
{
    public class UpdateMonthlyCalendarValidator : AbstractValidator<UpdateMonthlyCalendarCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMonthlyCalendarValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}