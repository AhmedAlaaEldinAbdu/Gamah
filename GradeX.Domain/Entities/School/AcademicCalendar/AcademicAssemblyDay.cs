

namespace GradeX.Domain.Entities.School
{
    public class AcademicAssemblyDay : BaseAuditableEntity
    {
        public Guid AcademicAssemblyId { get; set; }
        public virtual AcademicAssembly AcademicAssembly { get; set; }

        public Days Day { get; set; }
    }
}
