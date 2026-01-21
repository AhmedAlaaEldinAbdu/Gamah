using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.MonthlyCalendars.Dtos
{
    public class MonthlyCalendarMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime Day { get; set; }
        public MonthlyCalendarDuration Duration { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public Guid SchoolBranchesId { get; set; }
        public List<GradeCalendarMobileDto> Grade { get; set; } = new List<GradeCalendarMobileDto>();
        public List<ClassCalendarMobileDto> Class { get; set; } = new List<ClassCalendarMobileDto>();


    }
    public class GradeCalendarMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class ClassCalendarMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

}