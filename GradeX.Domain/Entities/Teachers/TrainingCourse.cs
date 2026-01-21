namespace GradeX.Domain.Entities.Teachers
{
    public class TrainingCourse : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public string Name { get; set; }
        public string ProviderName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CertificateImage { get; set; }
    }
}
