using GradeX.Domain.Entities.LookUps.City;
using GradeX.Domain.Entities.School.Invoice;

namespace GradeX.Domain.Entities.Customers
{
    public class Customer : BaseAuditableEntity
    {

        public Guid? SchoolBranchId { get; set; }
        public virtual SchoolBranches? SchoolBranch { get; set; }
        public Guid? StudentId { get; set; }
        public virtual Student? Student { get; set; }
        public string Name { get; set; }
        public CustomerType CustomerType { get; set; }
        public string NationalId { get; set; }
        public string Email { get; set; }
        public string AreaCode { get; set; }
        public string PhoneNumber { get; set; }
        public string? AdditionalAreaCode { get; set; }
        public string? AdditionalPhoneNumber { get; set; }
        public Guid RegionId { get; set; }
        public virtual Region Region { get; set; }
        public Guid LKCountryId { get; set; }
        public virtual LKCountries lKCountries { get; set; }
        public string? BuldingNo { get; set; }
        public string? StreetNo { get; set; }
        public string? Neighborhood { get; set; }
        public virtual ICollection<Invoice> Invoices { get; set; } = new HashSet<Invoice>();
        public Guid? GradeId { get; set; }
        public virtual Grade? Grade { get; set; }
        public Guid? ClassroomId { get; set; }
        public virtual Classroom? Classroom { get; set; }



    }
}
