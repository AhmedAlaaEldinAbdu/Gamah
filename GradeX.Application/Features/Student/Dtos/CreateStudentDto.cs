public class CreateStudentDto
{
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string ThirdName { get; set; }
    public string FourthName { get; set; }
    public Guid LKCountryId { get; set; }
    public DateTime DateOfBirth { get; set; }
    public bool HasDisability { get; set; }
    public string? DisabilityType { get; set; }
    public string? MotherNumber { get; set; }
    public string? MotherCountryCode { get; set; }
    public string? EmergencyNumber { get; set; }
    public string? EmergencyCountryCode { get; set; }
    public IFormFile? ProfilePicture { get; set; }
    public Guid? SchoolBrancheId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? ClassroomId { get; set; }
    public Guid ParentId { get; set; }
    public string? ParentNationalId { get; set; }   // رقم هوية الأب
    public string? StudentNationalId { get; set; }  // رقم هوية الطالب
    public Guid? NationalityId { get; set; }
    public IdentityType? IdentityType { get; set; } //نوع الهوية
    public bool? HasAnotherNationality { get; set; } // هل يمتلك جنسية أخرى
}


