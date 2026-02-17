

namespace GradeX.Application.Features.DailyReports.Commands.Delete
{
    public class DeleteDailyReportCommand : IRequest<TeacherResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}