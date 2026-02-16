namespace GradeX.Application.Features.Teachers.Dto
{
    public class GetTeacherByIdDto
    {
        public Guid TeacherId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public Guid? SchoolBranchId { get; set; }
        public string? SchoolBranchName { get; set; }
        public Guid LKCountryId { get; set; }
        public string CountryName { get; set; }
        public AppLanguage appLanguage { get; set; }
        public UserType UserType { get; set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? CityId { get; set; }
        public string? CityName { get; set; }
        public Guid? RegionId { get; set; }
        public string? RegionName { get; set; }
        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationUrl { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public string? PictureProfilePath { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BerthDate { get; set; }
        public Guid NationalityId { get; set; }
        public string NationalityName { get; set; }
        public string? Indrodaction { get; set; }
        public SocialStatus? SocialStatus { get; set; }
        public IdentityType? IdentityType { get; set; }
        public string? IdentityNumber { get; set; }
        public virtual List<GetTeacherLkQualificationDto> Qualifications { get; set; } = new List<GetTeacherLkQualificationDto>();
        public virtual List<GetTeacherExperienceDto> Experience { get; set; } = new List<GetTeacherExperienceDto>();
        public virtual List<GetTeacherLanguageDto> Languages { get; set; } = new List<GetTeacherLanguageDto>();
        public virtual List<GetTeacherCourseDto> Courses { get; set; } = new List<GetTeacherCourseDto>();
        public virtual List<GetTeacherMaterialDto> Materials { get; set; } = new List<GetTeacherMaterialDto>();
        public string? ResumeFile { get; set; }
        public string? IntroVideo { get; set; }
    }
    public class GetTeacherLkQualificationDto
    {
        public Guid Id { get; set; }
        public Guid LKQualificationId { get; set; }
        public string QualificationName { get; set; }
        public Guid CountryUniversityId { get; set; }
        public string CountryUniversityName { get; set; }
        public int GraduationYear { get; set; }
        public Guid LKUniversityId { get; set; }
        public string UniversityName { get; set; }
        public string College { get; set; }
        public string? Specialty { get; set; }
        public string certificateUrl { get; set; }
        public QualificationStudyType? QualificationStudyType { get; set; }
    }
    public class GetTeacherExperienceDto
    {
        public Guid Id { get; set; }
        public Guid? LKTeacherLevelId { get; set; }
        public string? TeacherLevelName { get; set; }
        public string SchoolName { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public string AcademicSubSystemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsPresent { get; set; }
        public virtual List<GetTeacherExperienceStageDto> Stages { get; set; } = new List<GetTeacherExperienceStageDto>();
        public virtual List<GetTeacherExperienceAttachmentDto> Attachments { get; set; } = new List<GetTeacherExperienceAttachmentDto>();
    }

    public class GetTeacherExperienceStageDto
    {
        public Guid Id { get; set; }
        public Guid LKSchoolStageId { get; set; }
        public string? StageName { get; set; }
    }
    public class GetTeacherMaterialDto
    {
        public Guid Materiald { get; set; }
        public string? MaterialName { get; set; }
    }

    public class GetTeacherExperienceAttachmentDto
    {
        public Guid Id { get; set; }
        public string File { get; set; }
    }
    public class GetTeacherLanguageDto
    {
        public Guid Id { get; set; }
        public Guid LKLanguageId { get; set; }
        public string LKLanguageName { get; set; }
        public Guid LKLanguageLevelId { get; set; }
        public string LKLanguageLevelName { get; set; }
    }
    public class GetTeacherCourseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ProviderName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CertificateImage { get; set; }
    }
}
