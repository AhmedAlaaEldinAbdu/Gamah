public class StudentApplicationDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public IdentityType? IdentityType { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string ThirdName { get; set; }
    public string FourthName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Guid? LKSchoolStageId { get; set; }
    public string? LKSchoolStageName { get; set; }
    public Guid GradeId { get; set; }
    public string GradeName { get; set; }
    public Guid TuitionFeesId { get; set; }
    public decimal TuitionAmount { get; set; }
    public List<string > Services { get; set; } = new List<string>();
    public Guid SchoolBrancheId { get; set; }
    public string SchoolName { get; set; }
    public Guid lKPaymentMethodId { get; set; }
    public string PaymentMethod {  get; set; }
    public Guid? InstallmentPlanId { get; set; }
    public List<StudentOffer> Offers { get; set; } = new List<StudentOffer>();
    public List<StudentPaidService> PaidServices { get; set; } = new List<StudentPaidService>();
    public List<StudentBooks> Books { get; set; } = new List<StudentBooks>();
    public decimal? Total { get; set; }
    public StudentApplicationStatus Status { get; set; }
    public string GuardianName { get; set; }
    public RelationshipType? RelationshipType { get; set; }
    public string? EducationalCustodyPath { get; set; }
    public bool HasPreviousSchool { get; set; }
    public string? PreviousSchoolName { get; set; }
    public string? StudentPhotoPath { get; set; }
    public string? GuardianIdentityPath { get; set; }
    public string? VaccinationCertificatePath { get; set; }
    public string? LastEducationCertificatePath { get; set; }
    // بيانات الأب
    public string? FatherName { get; set; }
    public string? FatherIdentityPath { get; set; }
    public string? FatherEducationalCertificatePath { get; set; }

    // بيانات الأم
    public string? MotherName { get; set; }
    public string? MotherIdentityPath { get; set; }
    public string? MotherEducationalCertificatePath { get; set; }
    public string? FamilyCardPath { get; set; } //كارت العائلة للمواطنين فقط
    public string? EditRequest {  get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid? NationalityId { get; set; }
    public string? NationalityName { get; set; }
    public Guid? Classroomid { get; set; }
    public StudentApplicationInterviewDto InterviewDto { get; set; }
    public StudentParentDto ParentInfo { get; set; }
}
public class StudentApplicationInterviewDto
{
    public DateTime? InterviewDate { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}
public class StudentParentDto
{
    public Guid ParentId { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public Guid? LKCountryId { get; set; }
    public string? LKCountryName { get; set; }
    public Guid? CityId { get; set; }
    public string? CityName { get; set; }
    public string? DistrictName { get; set; }
    public string? StreetName { get; set; }
    public string? BuildingNumber { get; set; }

}
public class StudentOffer
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public OfferType OfferType { get; set; }
    public decimal? Amount { get; set; }
    public decimal? Percentage { get; set; }
}

public class StudentBooks
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public double Price { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
}
public class StudentPaidService
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Amount { get; set; }


}


