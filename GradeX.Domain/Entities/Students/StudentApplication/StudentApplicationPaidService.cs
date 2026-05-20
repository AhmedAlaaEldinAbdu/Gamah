namespace GradeX.Domain.Entities.Students
{
    public class StudentApplicationPaidService : BaseAuditableEntity
    {
        public Guid TuitionFeesPaidServiceId { get; set; }
        public virtual TuitionFeesPaidService TuitionFeesPaidService { get; set; }
        public Guid StudentApplicationId { get; set; }
        public virtual StudentApplication StudentApplication { get; set; }
    }
}
