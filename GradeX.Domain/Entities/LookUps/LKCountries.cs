namespace GradeX.Domain.Entities.LookUps
{
    public class LKCountries : BaseLookupEntity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string CountryCode { get; set; }
        public string AreaCode { get; set; }
        public string flag { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<SchoolBranches> SchoolBranches { get; set; } = new List<SchoolBranches>();
        public virtual ICollection<AcademicSystemCountry> AcademicSystemCountry { get; set; } = new List<AcademicSystemCountry>();
    }
}
