namespace GradeX.Domain.Entities.Students
{
    public class StudentApplication : BaseAuditableEntity
    {
        public StudentApplicationStatus Status { get; set; }
        public Guid StudentId { get; set; }
        public virtual Student Student { get; set; }
        public Guid GradeId { get; set; }
        public virtual Grade Grade { get; set; }
        public Guid TuitionFeesId { get; set; }
        public  virtual TuitionFees TuitionFees { get; set; }
        public Guid SchoolBrancheId { get; set; }
        public  virtual SchoolBranches SchoolBranche { get; set; }
        public Guid lKPaymentMethodId { get; set; }
        public virtual LKPaymentMethod lKPaymentMethod { get; set; }
        public virtual ICollection<StudentApplicationOffer> StudentApplicationOffers { get; set; } = new HashSet<StudentApplicationOffer>();
        public virtual ICollection<StudentApplicationPaidService> StudentAspplicationPaidService { get; set; } = new HashSet<StudentApplicationPaidService>();

        public double? Total {  get; set; }
    }
}
