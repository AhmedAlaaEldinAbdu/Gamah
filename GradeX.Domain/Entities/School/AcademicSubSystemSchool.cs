using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.School
{
    public class AcademicSubSystemSchool : BaseAuditableEntity 
    {
        public Guid AcademicSubSystemId { get; set; }
        public virtual AcademicSubSystem AcademicSubSystem { get; set; }
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
    }
}
