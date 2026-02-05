namespace GradeX.Domain.Entities.LookUps
{
    public class LKUniversity : BaseLookupEntity
    {
        public Guid CountryId { get; set; }
        public virtual LKCountries Country { get; set; }
        public string CoutryCode { get; set; }
        public UniversityType UniversityType { get; set; }
        public bool IsSeed { get; set; }
    }
}
