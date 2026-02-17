
namespace GradeX.Application.Features.DailyReports.Queries.GetById
{
    public class GetDailyReportByIdQuery : IRequest<TeacherResponseResult<DailyReportDto>>
    {
        public Guid Id { get; set; }
    }
}