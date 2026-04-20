namespace GradeX.Domain.Entities.RegistrationAdvertisements
{
    public class RegistrationAdvertisementSchoolStage : BaseAuditableEntity
    {
        public Guid LKSchoolStageId { get; set; }
        public virtual LKSchoolStage LKSchoolStage { get; set; }

        public Guid RegistrationAdvertisementId { get; set; }
        public virtual RegistrationAdvertisement RegistrationAdvertisement { get; set; }
    }
}
