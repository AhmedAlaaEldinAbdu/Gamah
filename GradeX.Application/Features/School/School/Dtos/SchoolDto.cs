namespace GradeX.Application.Features.School.School.Dtos
{
    public class SchoolDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public List<Guid> AcademicSystemIds { get; set; }

        public DateTime FoundingDate { get; set; }
        public string? Description { get; set; }
        public string Services { get; set; }
        public int? NumberOfStudents { get; set; }
        public int? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public List<Guid> ApplicationFeaturesId { get; set; }
        public virtual FinancialDataDto FinancialData { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public SchoolStatus SchoolStatus { get; set; } = SchoolStatus.Pending;
        public SchoolGender SchoolGender { get; set; }
        public bool OtherBranches { get; set; }
        public List<string>? OldFilePath { get; set; }
        public List<Guid>? SchoolStageIds { get; set; }
        public List<Guid>? subSystemIds { get; set; }
        public string? TaxNumber { get; set; } //الرقم الضريبي

        public virtual IList<SchoolBranchesDto> SchoolBranches { get; set; } = new List<SchoolBranchesDto>();
        public virtual IList<FacilitiesDto> Facilities { get; set; } = new List<FacilitiesDto>();
        public virtual IList<LicensesAttachmentDto> LicensesAttachments { get; set; } = new List<LicensesAttachmentDto>();
    }
    public class LicensesAttachmentDto
    {
        public IFormFile AttachmentFile { get; set; }
        public string AttachmentName { get; set; }
    }
    public class FinancialDataDto
    {
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string AccountNumber { get; set; }
    }
    public class LicensesAttachmentFacilitiesDto
    {
        public IFormFile AttachmentFile { get; set; }
        public string AttachmentName { get; set; }
    }
    public class FacilitiesDto
    {
        public Guid? Id { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public List<string>? OldFacilitiesFilePath { get; set; }
        public virtual ICollection<LicensesAttachmentFacilitiesDto> LicensesAttachmentFacilitiesDto { get; set; } = new List<LicensesAttachmentFacilitiesDto>();
    }
    public class SchoolBranchesDto
    {
        public Guid LKCountryId { get; set; }
        public string City { get; set; }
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
        public string? Address { get; set; } //Full address
        public IFormFile? Logo { get; set; }
        public virtual IList<SchoolImageAttachmentsDto> SchoolImageAttachmentsDto { get; set; } = new List<SchoolImageAttachmentsDto>();
    }
    public class SchoolImageAttachmentsDto
    {
        public Guid? Id { get; set; }
        public IFormFile AttachmentFile { get; set; }
        public string Name { get; set; }
    }
}
