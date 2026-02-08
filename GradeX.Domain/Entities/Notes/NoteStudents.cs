using GradeX.Domain.Entities.Messages;
using GradeX.Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Notes
{
    public class NoteStudents : BaseAuditableEntity
    {
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public Guid NoteId { get; set; }
        public virtual Note Note { get; set; }
    }
}
