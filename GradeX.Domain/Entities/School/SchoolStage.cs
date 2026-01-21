namespace GradeX.Domain.Entities.School
{
    public class SchoolStage : BaseAuditableEntity
    {
        public Guid SchoolId { get; set; }
        public virtual School School { get; set; }
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }

    }
}
