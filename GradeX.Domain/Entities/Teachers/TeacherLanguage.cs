using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherLanguage : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid LKLanguageId { get; set; }
        public virtual LKLanguage LKLanguage { get; set; }

        public Guid LKLanguageLevelId { get; set; }
        public virtual LKLevel LKLanguageLevel { get; set; }
    }
}
