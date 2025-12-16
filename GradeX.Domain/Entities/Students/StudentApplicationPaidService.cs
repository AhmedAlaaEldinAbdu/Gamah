namespace GradeX.Domain.Entities.Students
{
    public class StudentApplicationPaidService : BaseAuditableEntity
    {
        public Guid OfferId { get; set; }
        public virtual Offer Offer { get; set; }
        public Guid StudentApplicationId { get; set; }
        public virtual StudentApplication StudentApplication { get; set; }
    }
}
