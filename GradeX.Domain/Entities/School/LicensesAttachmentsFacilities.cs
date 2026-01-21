namespace GradeX.Domain.Entities.School
{
    public class LicensesAttachmentsFacilities : BaseAuditableEntity
    {
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string? AttachmentName { get; set; }
        public Guid LKFacilitieId { get; set; }
        public virtual LKFacilities LKFacilities { get; set; }
    }
}
