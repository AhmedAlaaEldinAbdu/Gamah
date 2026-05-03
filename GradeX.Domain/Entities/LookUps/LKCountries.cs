using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.Leaves;
using GradeX.Domain.Entities.LookUps.City;
using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.School.Contracts;

namespace GradeX.Domain.Entities.LookUps
{
    public class LKCountries : BaseLookupEntity
    {
        public string CountryCode { get; set; }
        public string AreaCode { get; set; }
        public string flag { get; set; }
        public bool IsSeed { get; set; }
        public virtual ICollection<Region> Regions { get; set; } = new List<Region>();
        public virtual ICollection<Leave> Leaves { get; set; } = new List<Leave>();
        public virtual ICollection<SchoolBranches> SchoolBranches { get; set; } = new List<SchoolBranches>();
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<AcademicSystemCountry> AcademicSystemCountry { get; set; } = new List<AcademicSystemCountry>();
        public virtual ICollection<JobAdvertisementCountry> JobAdvertisementCountries { get; set; } = new HashSet<JobAdvertisementCountry>();
        public virtual ICollection<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
        public virtual ICollection<Parent> Parents { get; set; } = new HashSet<Parent>();
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();

        public virtual ICollection<Student> StudentsByNationality { get; set; }

        public virtual ICollection<SchoolContract> SchoolContracts { get; set; } = new HashSet<SchoolContract>();

        public virtual ICollection<LKUniversity> LKUniversity { get; set; } = new HashSet<LKUniversity>();
        public virtual ICollection<TeacherQualification> TeachersQualification { get; set; } = new HashSet<TeacherQualification>();
    }
}
