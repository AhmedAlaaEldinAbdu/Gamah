namespace GradeX.Domain.Entities.School
{
    public class SchoolApplicationFeature : BaseAuditableEntity
    {
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
        public Guid LKApplicationFeatureId { get; set; }
        public virtual LKApplicationFeatures LKApplicationFeature { get; set; }
    }
}
