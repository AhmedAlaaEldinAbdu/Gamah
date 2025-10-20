namespace GradeX.Domain.Entities.LookUps
{
    public class LKFacilities : BaseLookupEntity
    {
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? SchoolId { get; set; }
        public virtual School.School? School { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<LicensesAttachmentsFacilities>? LicensesAttachmentsFacilities { get; set; } = new HashSet<LicensesAttachmentsFacilities>();
    }
}
