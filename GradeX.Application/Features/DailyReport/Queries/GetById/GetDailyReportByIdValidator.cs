

namespace GradeX.Application.Features.DailyReports.Queries.GetById
{
    public class GetDailyReportByIdValidator : AbstractValidator<GetDailyReportByIdQuery>
    {
        public GetDailyReportByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("DailyReport.IdRequired");
        }
    }
}
