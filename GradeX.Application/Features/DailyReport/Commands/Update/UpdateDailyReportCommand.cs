
namespace GradeX.Application.Features.DailyReports.Commands.Update
{
    public class UpdateDailyReportCommand : CreateDailyReportDto, IRequest<TeacherResponseResult<DailyReportDto>>
    {
        public Guid Id { get; set; }


    }
}