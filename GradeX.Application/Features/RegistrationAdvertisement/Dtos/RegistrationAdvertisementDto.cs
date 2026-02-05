
public class RegistrationAdvertisementDto
{
    public Guid Id { get; set; }
    public Guid LKSchoolStageId { get; set; }
    public string StageNameAr { get; set; }
    public string StageNameEn { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public RegistrationAdvertisementStatus Status { get; set; }


}


