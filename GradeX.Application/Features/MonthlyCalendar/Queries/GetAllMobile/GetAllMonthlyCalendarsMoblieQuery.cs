
using GradeX.Application.Features.MonthlyCalendars.Dtos;

namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetAll
{
    public class GetAllMonthlyCalendarsMoblieQuery : IRequest<ResponseResult<GetAllMonthlyCalendarMobileDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public DateTime? Date { get; set; }
        public  Guid SchoolBrancheId { get; set; }
        public string Language { get; set; } = "ar";

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public Guid? grade { get; set; }
        public string? search { get; set; }


    }
}