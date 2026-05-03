
namespace GradeX.Application.Features.School.AcademicCalendar.Query.GetAll
{
    public class GetAllAcademicCalendarsRequest
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public string? Search { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid? GradeId { get; set; }
    }
}
