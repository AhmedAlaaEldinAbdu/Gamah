namespace GradeX.Domain.Entities.Education
{
    public class MaterialGrade : BaseAuditableEntity
    {
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid materialId { get; set; }
        public virtual Material material { get; set; }

    }
}
