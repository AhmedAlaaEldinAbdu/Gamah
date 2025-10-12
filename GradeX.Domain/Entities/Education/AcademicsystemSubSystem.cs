using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Education
{
    public class AcademicsystemSubSystem : BaseAuditableEntity
    {
        public Guid AcademicSystemId { get; set; }
        public virtual AcademicSystem AcademicSystem { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public virtual AcademicSubSystem AcademicSubSystem { get; set; }

    }
}
