using GradeX.Domain.Entities.Customers;
using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.LookUps.City
{
    public class Region : BaseLookupEntity
    {
        public Guid LKCountryId { get; set; }
        public virtual LookUps.LKCountries LKCountry { get; set; }
        public string? CountryCode { get; set; }
        public virtual ICollection<City> Cities { get; set; } = new List<City>();
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();

    }
}
