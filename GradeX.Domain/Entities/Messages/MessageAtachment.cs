using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Messages
{
    public class MessageAtachment : BaseAuditableEntity
    {
        public Guid MessageId { get; set; }
        public virtual Message Message { get; set; }

        public string fileUrl {  get; set; }
        public string fileName { get; set; }
    }
}
