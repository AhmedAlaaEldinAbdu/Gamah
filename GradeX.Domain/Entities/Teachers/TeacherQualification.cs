namespace GradeX.Domain.Entities.Teachers
{
    public class TeacherQualification : BaseAuditableEntity
    {
        public Guid TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
        public Guid LKQualificationId { get; set; }
        public virtual LKQualification LKQualification { get; set; }
        public int GraduationYear { get; set; }
        public Guid? CountryUniversityId { get; set; }
        public virtual LKCountries? LKCountriesUniversity { get; set; }
        public Guid? LKUniversityId { get; set; }
        public virtual LKUniversity? LKUniversity { get; set; }
        public string College { get; set; }
        public string? Specialty { get; set; }
        public string certificateUrl { get; set; }
        public QualificationStudyType? QualificationStudyType { get; set; }
    }
}
