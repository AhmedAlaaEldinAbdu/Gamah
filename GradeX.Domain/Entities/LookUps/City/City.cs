using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.LookUps.City
{
    public class City : BaseLookupEntity
    {
        public Guid RegionId { get; set; }
        public virtual Region Region { get; set; }
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();

    }
}
