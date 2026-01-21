namespace GradeX.Domain.Entities.Teachers
{
    public class PersonalSkills : BaseAuditableEntity
    { 
        public string Name { get; set; }
        public string? NameEn { get; set; }
        public virtual ICollection<JobAdvertismentPersonalSkills> JobAdvertismentPersonalSkills { get; set; } = new HashSet<JobAdvertismentPersonalSkills>();
    }
}
