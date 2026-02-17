

namespace GradeX.Application.Features.DailyReports.Commands.Create
{
    public class CreateDailyReportValidator : AbstractValidator<CreateDailyReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateDailyReportValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;


        }


    }
}
