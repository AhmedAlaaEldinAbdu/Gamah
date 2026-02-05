namespace GradeX.Domain.Entities.RegistrationAdvertisements
{
    public class RegistrationAdvertisement : BaseAuditableEntity
    {
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public RegistrationAdvertisementStatus Status { get; set; }



    }
}
