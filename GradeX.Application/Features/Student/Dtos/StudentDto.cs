public class StudentDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string ThirdName { get; set; }
    public string FourthName { get; set; }
    public Guid LKCountryId { get; set; }
    public string lKCountries { get; set; }
    public DateTime DateOfBirth { get; set; }
    public bool HasDisability { get; set; }
    public string? DisabilityType { get; set; }
    public string? MotherNumber { get; set; }
    public string? MotherCountryCode { get; set; }
    public string? EmergencyNumber { get; set; }
    public string? EmergencyCountryCode { get; set; }
    public string? ProfilePicture { get; set; }
    public Guid? SchoolBrancheId { get; set; }
    public string? SchoolBranches { get; set; }
    public Guid? GradeId { get; set; }
    public string? Grade { get; set; }
    public string? ClassName { get; set; }
    public Guid ParentId { get; set; }
    public string? ParentNationalId { get; set; }   // رقم هوية الأب
    public string? StudentNationalId { get; set; }  // رقم هوية الطالب
    public Guid? NationalityId { get; set; }
    public string? Nationality { get; set; }
    public IdentityType? IdentityType { get; set; } //نوع الهوية
    public bool IsAssignToClassroom { get; set; } = false;
    public bool? HasAnotherNationality { get; set; } // هل يمتلك جنسية أخرى

}


