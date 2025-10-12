namespace GradeX.Domain.Entities.School
{
    public class SchoolUpdateRequest : BaseAuditableEntity
    {
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
        public string RequestText { get; set; }
        public Guid RequestedBy { get; set; }
        public SchoolStatus SchoolStatus { get; set; }
    }
}
