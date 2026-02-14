namespace GradeX.Domain.Entities.School
{
    public class SchoolAttacment : BaseAuditableEntity
    {
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public Guid SchoolBranchesId { get; set; }
        public virtual SchoolBranches SchoolBranches { get; set; }
    }
}
