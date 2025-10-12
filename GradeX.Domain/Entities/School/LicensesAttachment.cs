namespace GradeX.Domain.Entities.School
{
    public class LicensesAttachment : BaseAuditableEntity
    {
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string? AttachmentName { get; set; }
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
    }
}
