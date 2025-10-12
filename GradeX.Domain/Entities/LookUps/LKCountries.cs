using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKCountries : BaseLookupEntity
    {

        public string CountryCode { get; set; }
        public string AreaCode { get; set; }
        public string flag { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<SchoolBranches> SchoolBranches { get; set; } = new List<SchoolBranches>();
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<AcademicSystemCountry> AcademicSystemCountry { get; set; } = new List<AcademicSystemCountry>();
    }
}
