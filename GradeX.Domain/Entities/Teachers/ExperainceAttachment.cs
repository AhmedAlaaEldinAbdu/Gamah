using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Teachers
{
    public class ExperainceAttachment : BaseAuditableEntity
    {
        public string FilePath { get; set; }
        public Guid ExperainceId { get; set; }
        public virtual Experaince Experaince { get; set; }
    }
}
