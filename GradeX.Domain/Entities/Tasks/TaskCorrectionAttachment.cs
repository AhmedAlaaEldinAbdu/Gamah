namespace GradeX.Domain.Entities.Tasks
{
    public class TaskCorrectionAttachment : BaseAuditableEntity
    {
        public Guid TaskCorrectionId { get; set; }
        public virtual TaskCorrection TaskCorrection { get; set; }

        public string FileUrl { get; set; }
    }
}
