
namespace GradeX.Application.Features.DailyReports.Commands.Update
{
    public class UpdateDailyReportValidator : AbstractValidator<UpdateDailyReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDailyReportValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;






        }



    }
}