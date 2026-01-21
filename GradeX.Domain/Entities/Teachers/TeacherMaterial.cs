namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherMaterial : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher{ get; set; }
        public Guid MaterialId { get; set; }
        public virtual Material Material{ get; set; }
    }
}
