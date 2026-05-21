

using GradeX.Domain.Entities.Books;

namespace GradeX.Domain.Entities.Students
{
    public class StudentApplicationBook : BaseAuditableEntity
    {
        public Guid BookId { get; set; }
        public virtual Book Book { get; set; }
        public Guid StudentApplicationId { get; set; }
        public virtual StudentApplication StudentApplication { get; set; }
    }
}
