namespace GradeX.Domain.Entities.Education
{
    public class AcademicSystemCountry : BaseAuditableEntity
    {
        public Guid AcademicSystemId { get; set; }
        public virtual AcademicSystem AcademicSystem { get; set; }

        public Guid LKCountryId { get; set; }
        public virtual LKCountries lKCountries { get; set; }
    }
}
