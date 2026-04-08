
using GradeX.Application.Features.MonthlyCalendars.Dtos;

namespace GradeX.Application.Features.MonthlyCalendars.Queries.GetAll
{
    public class GetAllMonthlyCalendarsTeacherQuery : IRequest<ResponseResult<GetAllMonthlyCalendarMobileDto>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public  Guid SchoolBrancheId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }




    }
}