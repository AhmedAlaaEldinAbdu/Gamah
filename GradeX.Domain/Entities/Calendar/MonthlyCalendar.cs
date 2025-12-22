using GradeX.Domain.Entities.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Calendar
{
    public class MonthlyCalendar : BaseAuditableEntity
    {
        public string NameAr {  get; set; }
        public string NameEn { get; set; }
        public DateTime Day { get; set; }
        public MonthlyCalendarDuration Duration { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
        public virtual ICollection<MonthlyCalendarGrade> MonthlyCalendarGrade { get; set; } = new HashSet<MonthlyCalendarGrade>();
        public virtual ICollection<MonthlyCalendarClass> MonthlyCalendarClass { get; set; } = new HashSet<MonthlyCalendarClass>();



    }
}
