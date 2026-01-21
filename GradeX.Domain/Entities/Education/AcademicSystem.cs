namespace GradeX.Domain.Entities.Education
{
    public class AcademicSystem : BaseAuditableEntity
    {
        public string NameAr { get; set; }
        public string? NameEn { get; set; }
        public virtual ICollection<AcademicsystemSubSystem> AcademicsystemSubSystem { get; set; } = new List<AcademicsystemSubSystem>();
        public virtual ICollection<AcademicSystemCountry> AcademicSystemCountry { get; set; } = new List<AcademicSystemCountry>();
        public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
        public virtual ICollection<AcademicSystemSchool> AcademicSystemSchools { get; set; } = new HashSet<AcademicSystemSchool>();


    }
}
