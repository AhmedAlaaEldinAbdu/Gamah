using GradeX.Domain.Entities.Books;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Education
{
    public class Material : BaseAuditableEntity
    {
        public string Name { get; set; }
        public MaterialLevel MaterialLevel { get; set; }
        public virtual ICollection<MaterialStage> MaterialStages { get; set; } = new HashSet<MaterialStage>();
        public virtual ICollection<BookGrade> BookGrades { get; set; } = new HashSet<BookGrade>();


    }
}
