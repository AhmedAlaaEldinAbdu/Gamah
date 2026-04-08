using GradeX.Application.Features.DailyReport.Dtos;

namespace GradeX.Application.Features.DailyReport.Queries.GetDailyReportByStudentId
{
    public class GetDailyReportByStudentIdQuery : IRequest<ResponseResult<GetAllDailyReportByStudentIdDto>>
    {
        public Guid StudentId { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
