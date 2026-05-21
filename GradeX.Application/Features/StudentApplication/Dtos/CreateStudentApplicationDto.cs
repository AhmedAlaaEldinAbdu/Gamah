public class CreateStudentApplicationDto
{
    public Guid StudentId { get; set; }
    public IdentityType? IdentityType { get; set; } //نوع الهوية
    public Guid GradeId { get; set; }
    public Guid TuitionFeesId { get; set; }
    public Guid SchoolBrancheId { get; set; }
    public Guid lKPaymentMethodId { get; set; }
    // public Guid? InstallmentPlanId { get; set; }
    // public List<Guid> OfferIds { get; set; } = new List<Guid>();
    public List<Guid> PaidServiceIds { get; set; } = new List<Guid>();
    public List<Guid>? Books { get; set; } = new List<Guid>();
    public decimal? Total { get; set; }
    public string GuardianName { get; set; } = null!;
    public RelationshipType? RelationshipType { get; set; }
    public IFormFile? EducationalCustody { get; set; }
    public bool HasPreviousSchool { get; set; }
    public string? PreviousSchoolName { get; set; }
    public IFormFile? StudentPhoto { get; set; }
    public IFormFile? GuardianIdentity { get; set; }
    public IFormFile? VaccinationCertificate { get; set; }
    public IFormFile? LastEducationCertificate { get; set; }
    public IFormFile? FamilyCardPath { get; set; } //كارت العائلة للمواطنين فقط

    // بيانات الأب
    public string? FatherName { get; set; }
    public IFormFile? FatherIdentity { get; set; }
    public IFormFile? FatherEducationalCertificate { get; set; }

    // بيانات الأم
    public string? MotherName { get; set; }
    public IFormFile? MotherIdentity { get; set; }
    public IFormFile? MotherEducationalCertificate { get; set; }
}


