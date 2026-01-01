using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Notes
{
    public class NoteAttachment : BaseAuditableEntity
    {
        public Guid NoteId { get; set; }
        public virtual Note Note { get; set; }
        public string fileUrl { get; set; }
        public string fileName { get; set; }
    }
}
