using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Teachers
{
    public class Experaince : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid? LKTeacherLevelId { get; set; }
        public virtual LKTeacherLevel? LKTeacherLevel { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public virtual Domain.Entities.Education.AcademicSubSystem? AcademicSubSystem { get; set; }
        public string SchoolName { get; set; }
        public virtual ICollection<ExperainceStage> ExperainceStages { get; set; } = new HashSet<ExperainceStage>();

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsPresent {  get; set; }

        public virtual ICollection<ExperainceAttachment> ExperainceAttachments { get; set; } = new HashSet<ExperainceAttachment>();

    }
}
