using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Calendar
{
    public class MonthlyCalendarGrade : BaseAuditableEntity
    {
        public Guid MonthlyCalendarId { get; set; }
        public virtual MonthlyCalendar MonthlyCalendar { get; set; }
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }

    }
}
