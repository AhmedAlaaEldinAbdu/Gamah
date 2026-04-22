
public class RegistrationAdvertisementDto
{
    public Guid Id { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
        public Guid? SchoolBranchesId { get; set; }
    public RegistrationAdvertisementStatus Status { get; set; }

    public List<LKSchoolStageAdvertisement> LKSchoolStages { get; set; } = new List<LKSchoolStageAdvertisement>();


}

public class LKSchoolStageAdvertisement
{
    public Guid LKSchoolStageId { get; set; }
    public string StageNameAr { get; set; }
    public string StageNameEn { get; set; }

}


