namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetAllSchoolDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid AcademicSystemId { get; set; }
        public DateTime FoundingDate { get; set; }
        public string? Description { get; set; }
        public string Services { get; set; }
        public int? NumberOfStudents { get; set; }
        public int? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual GetAllFinancialDataDto FinancialData { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public SchoolStatus SchoolStatus { get; set; }
        public SchoolGender SchoolGender { get; set; }
        public bool OtherBranches { get; set; }
        public List<GetAllSchoolStageDto> SchoolStagesDto { get; set; } = new List<GetAllSchoolStageDto>();
        public List<GetAllApplicationFeaturesDto> ApplicationFeaturesDto { get; set; } = new List<GetAllApplicationFeaturesDto>();
        public virtual ICollection<GetAllLicensesAttachmentDto> LicensesAttachments { get; set; } = new List<GetAllLicensesAttachmentDto>();
        public virtual ICollection<GetAllSchoolBranchesDto> SchoolBranches { get; set; } = new List<GetAllSchoolBranchesDto>();
        public virtual ICollection<GetAllFacilitiesDto> Facilities { get; set; } = new List<GetAllFacilitiesDto>();
    }
    public class GetAllApplicationFeaturesDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public Guid LKApplicationFeatureId { get; set; }
    }
    public class GetAllSchoolStageDto
    {
        public Guid LKSchoolStageId { get; set; }
        public string LKSchoolStageNameAr { get; set; } = string.Empty;
        public string LKSchoolStageNameEn { get; set; } = string.Empty;
    }
    public class GetAllLicensesAttachmentDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
    public class GetAllFinancialDataDto
    {
        public Guid Id { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string AccountNumber { get; set; }
    }
    public class GetAllLicensesAttachmentFacilitiesDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
        public string AttachmentName { get; set; }
        public Guid LKFacilitiesId { get; set; }
    }
    public class GetAllFacilitiesDto
    {
        public Guid Id { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public virtual ICollection<GetAllLicensesAttachmentFacilitiesDto> LicensesAttachmentsFacilities { get; set; } = new List<GetAllLicensesAttachmentFacilitiesDto>();
    }
    public class GetAllSchoolBranchesDto
    {
        public Guid Id { get; set; }
        public Guid LKCountryId { get; set; }
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public string buildingNumber { get; set; }
        public string ZipCode { get; set; }
        public int BuildingCount { get; set; }
        public int ClassCount { get; set; }
        public double SchoolSpace { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        public string? Logo { get; set; }

        public virtual ICollection<GetAllSchoolImageAttachmentDto> SchoolImageAttachments { get; set; } = new List<GetAllSchoolImageAttachmentDto>();
    }
    public class GetAllSchoolImageAttachmentDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
    }
}
