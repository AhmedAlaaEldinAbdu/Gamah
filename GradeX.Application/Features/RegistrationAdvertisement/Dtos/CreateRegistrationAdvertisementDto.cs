
public class CreateRegistrationAdvertisementDto
{

    public List<Guid> LKSchoolStageIds { get; set; } = new List<Guid>();
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid? SchoolBranchesId { get; set; }
}


