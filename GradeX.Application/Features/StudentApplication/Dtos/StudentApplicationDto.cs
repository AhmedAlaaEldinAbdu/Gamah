
public class StudentApplicationDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string ThirdName { get; set; }
    public string FourthName { get; set; }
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
    public double? Total { get; set; }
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


}
public class StudentOffer
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    public OfferType OfferType { get; set; }

    public decimal? Amount { get; set; }

    public decimal? Percentage { get; set; }
}
public class StudentPaidService
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public decimal Amount { get; set; }

}


