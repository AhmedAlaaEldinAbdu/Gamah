using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.Teachers
{
    public class Teacher : BaseAuditableEntity
    {
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
        public Guid? SchoolBrancheId { get; set; }
        public virtual Domain.Entities.School.SchoolBranches? SchoolBranches { get; set; }

    }
}
