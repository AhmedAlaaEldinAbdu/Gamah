
public class CustomerDto
{
    public Guid? SchoolBranchId { get; set; }
    public Guid? StudentId { get; set; }

    public Guid Id { get; set; }
    public string Name { get; set; }
    public CustomerType CustomerType { get; set; }
    public string NationalId { get; set; }
    public string Email { get; set; }
    public string AreaCode { get; set; }
    public string PhoneNumber { get; set; }
    public string? AdditionalAreaCode { get; set; }
    public string? AdditionalPhoneNumber { get; set; }
    public Guid RegionId { get; set; }
    public string Region { get; set; }
    public Guid LKCountryId { get; set; }
    public string lKCountries { get; set; }
    public string? BuldingNo { get; set; }
    public string? StreetNo { get; set; }
    public string? Neighborhood { get; set; }
    public Guid? GradeId { get; set; }
    public string?  GradeName { get; set; }
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }


}


