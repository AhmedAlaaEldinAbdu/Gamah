namespace GradeX.Domain.Entities.School
{
    public class JobAdvertisementCountry : BaseAuditableEntity
    {
        public Guid JobAdvertisementId { get; set; }
        public virtual JobAdvertisement JobAdvertisement { get; set; }
        public Guid LKCountryId { get; set; }
        public virtual LKCountries LKCountries { get; set; }
    }
}
