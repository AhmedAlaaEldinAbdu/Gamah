
namespace GradeX.Application.Features.DailyReports.Queries.GetAll
{
    public class GetAllDailyReportsQuery : IRequest<TeacherResponseResult<GetAllDailyReportDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;


    }
}