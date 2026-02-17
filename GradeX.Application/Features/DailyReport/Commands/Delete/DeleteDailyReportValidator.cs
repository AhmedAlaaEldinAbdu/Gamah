
namespace GradeX.Application.Features.DailyReports.Commands.Delete
{
    public class DeleteDailyReportValidator : AbstractValidator<DeleteDailyReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDailyReportValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("DailyReport.IdRequired");
        }
    }
}
