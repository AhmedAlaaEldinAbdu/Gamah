using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Calendar
{
    public  class MonthlyCalendarClass : BaseAuditableEntity
    {
        public Guid MonthlyCalendarId { get; set; }
        public virtual MonthlyCalendar MonthlyCalendar { get; set; }
        public Guid ClassroomId { get; set; }
        public virtual Classroom Classroom { get; set; }
    }
}
