using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Education
{
    public class MaterialStage :BaseAuditableEntity
    {
        public Guid lKSchoolStageId { get; set; }
        public virtual LKSchoolStage lKSchoolStage {  get; set; }
        public Guid materialId { get; set; }
        public virtual Material material { get; set; }

    }
}
