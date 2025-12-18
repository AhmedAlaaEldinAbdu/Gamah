
using GradeX.Domain.Entities.School;
using Microsoft.AspNetCore.Http;

public class CreateStudentApplicationDto
{
    public Guid StudentId { get; set; }
    public Guid GradeId { get; set; }
    public Guid TuitionFeesId { get; set; }
    public Guid SchoolBrancheId { get; set; }
    public Guid lKPaymentMethodId { get; set; }
    public  List<Guid> OfferIds { get; set; } = new List<Guid>();
    public List<Guid> PaidServiceIds { get; set; } = new List<Guid>();
    public double? Total { get; set; }
    public string GuardianName { get; set; } = null!;
    public RelationshipType? RelationshipType { get; set; }
    public FormFile? EducationalCustody { get; set; }
    public bool HasPreviousSchool { get; set; }
    public string? PreviousSchoolName { get; set; }
    public FormFile? StudentPhoto { get; set; }
    public FormFile? GuardianIdentity { get; set; }
    public FormFile? VaccinationCertificate { get; set; }
    public FormFile? LastEducationCertificate { get; set; }
}


