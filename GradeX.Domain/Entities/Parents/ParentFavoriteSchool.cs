namespace GradeX.Domain.Entities.Parents
{
    public class ParentFavoriteSchool : BaseAuditableEntity
    {
        public virtual Parent Parent { get; set; }
        public Guid ParentId { get; set; }

        public virtual SchoolBranches SchoolBranche { get; set; }
        public Guid SchoolBranchId { get; set; }
    }
}
