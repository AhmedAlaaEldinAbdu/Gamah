using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Tasks
{
    public class TaskSubmissionAttachment : BaseAuditableEntity
    {
        public Guid TaskStudentId { get; set; }
        public virtual TaskStudent TaskStudent { get; set; }

        public string FileUrl { get; set; }

    }
}
