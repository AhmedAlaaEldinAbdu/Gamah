

public class GetAllStudentApplicationDto 
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string ThirdName { get; set; }
    public string FourthName { get; set; }
    public Guid? LKSchoolStageId { get; set; }
    public string? LKSchoolStageNameAr { get; set; }
    public string? LKSchoolStageNameEn { get; set; }

    public StudentApplicationStatus Status { get; set; }

    public string? EducationalCustodyPath { get; set; }
    public bool HasPreviousSchool { get; set; }
    public string? PreviousSchoolName { get; set; }
    public string? StudentPhotoPath { get; set; }
    public string? GuardianIdentityPath { get; set; }
    public string? VaccinationCertificatePath { get; set; }
    public string? LastEducationCertificatePath { get; set; }

    public DateTime Created { get; set; }

}

