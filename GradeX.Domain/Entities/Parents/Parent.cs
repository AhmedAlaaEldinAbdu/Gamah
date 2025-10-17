using GradeX.Domain.Entities.UserManagement;

namespace GradeX.Domain.Entities.Parents
{
    public class Parent : BaseAuditableEntity
    {
        public string UserId { get; set;}
        public virtual ApplicationUser User { get; set;}    
    }
}
