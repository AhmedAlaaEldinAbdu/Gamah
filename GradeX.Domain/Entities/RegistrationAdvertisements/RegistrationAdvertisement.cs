namespace GradeX.Domain.Entities.RegistrationAdvertisements
{
    public class RegistrationAdvertisement : BaseAuditableEntity
    {

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public RegistrationAdvertisementStatus Status { get; set; }
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }

        public virtual ICollection<RegistrationAdvertisementSchoolStage> RegistrationAdvertisementSchoolStages { get; set; } = new HashSet<RegistrationAdvertisementSchoolStage>();
    }
}
