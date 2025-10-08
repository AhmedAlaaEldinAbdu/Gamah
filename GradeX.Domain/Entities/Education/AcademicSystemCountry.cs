namespace GradeX.Domain.Entities.Education
{
    public class AcademicSystemCountry : BaseAuditableEntity
    {
        public Guid AcademicSystemId { get; set; }
        public AcademicSystem AcademicSystem { get; set; }

        public Guid LKCountryId { get; set; }
        public LKCountries lKCountries { get; set; }
    }
}
