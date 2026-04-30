namespace GradeX.Domain.Entities.SchoolOwners
{
    public class SchoolOwner : BaseAuditableEntity
    {
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
