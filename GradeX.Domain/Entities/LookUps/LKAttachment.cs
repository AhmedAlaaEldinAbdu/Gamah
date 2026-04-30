namespace GradeX.Domain.Entities.LookUps
{
    public class LKAttachment : BaseAuditableEntity
    {
        public string Url { get; set; }
        public string? Background { get; set; }
        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; } = new List<ApplicationUser>();
    }
}
