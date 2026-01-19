using GradeX.Application.Features.MonthlyCalendars.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.MonthlyCalendars.Dtos
{
    public class GetAllMonthlyCalendarMobileDto : PaginationResultDto
    {
        public List<MonthlyCalendarMobileDto> MonthlyCalendarDto { get; set; } = new List<MonthlyCalendarMobileDto>();

    }
}
