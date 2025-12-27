namespace GradeX.Domain.Entities.Tasks
{
    public class SchoolTask : BaseAuditableEntity
    {
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }
        public Guid ClassroomId { get; set; }
        public virtual Classroom Classroom { get; set; }
        public Guid MaterialId { get; set; }
        public virtual Material Material { get; set; }
        public string NameAr {  get; set; }
        public string NameEn { get; set; }
        public TaskType TaskType { get; set; }
        public DateTime Date { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int? StartPageNumber { get; set; }
        public int? EndPageNumber { get; set;}
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public AssignmentType AssignmentType { get; set; }
        public virtual ICollection<TaskStudent> TaskStudents { get; set; } = new HashSet<TaskStudent>();
        public virtual ICollection<SchoolTaskAttachment> Attachments { get; set; } = new HashSet<SchoolTaskAttachment>();
        public Guid SchoolBranchesId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches SchoolBranches { get; set; }


    }
}
