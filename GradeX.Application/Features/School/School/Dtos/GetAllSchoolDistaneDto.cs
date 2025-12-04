using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetAllSchoolDistaneDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid AcademicSystemId { get; set; }
        public DateTime FoundingDate { get; set; }
        public string? Description { get; set; }
        public string Services { get; set; }
        public int? NumberOfStudents { get; set; }
        public int? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual GetAllFinancialDataMobileDto FinancialData { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public SchoolStatus SchoolStatus { get; set; } 
        public SchoolGender SchoolGender { get; set; }
        public bool OtherBranches { get; set; }
        public List<GetAllSchoolStageMobileDto> SchoolStagesDto { get; set; } = new List<GetAllSchoolStageMobileDto>();
        public List<GetAllApplicationFeaturesMobileDto> ApplicationFeaturesDto { get; set; } = new List<GetAllApplicationFeaturesMobileDto>();
        public virtual ICollection<GetAllLicensesAttachmentMobileDto> LicensesAttachments { get; set; } = new List<GetAllLicensesAttachmentMobileDto>();
        public virtual ICollection<GetAllSchoolBranchesMobileDto> SchoolBranches { get; set; } = new List<GetAllSchoolBranchesMobileDto>();
        public virtual ICollection<GetAllFacilitiesMobileDto> Facilities { get; set; } = new List<GetAllFacilitiesMobileDto>();
    }
    public class GetAllApplicationFeaturesMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid LKApplicationFeatureId { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class GetAllSchoolStageMobileDto
    {
        public Guid LKSchoolStageId { get; set; }
        public string LKSchoolStageName { get; set; } = string.Empty;
    }
    public class GetAllLicensesAttachmentMobileDto
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class GetAllFinancialDataMobileDto
    {
        public Guid Id { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string AccountNumber { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class GetAllLicensesAttachmentFacilitiesMobileDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
        public string AttachmentName { get; set; }
        public Guid LKFacilitiesId { get; set; }
    }
    public class GetAllFacilitiesMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public Guid SchoolId { get; set; }
        public virtual ICollection<GetAllLicensesAttachmentFacilitiesMobileDto> LicensesAttachmentsFacilities { get; set; } = new List<GetAllLicensesAttachmentFacilitiesMobileDto>();
    }
    public class GetAllSchoolBranchesMobileDto
    {
        public Guid Id { get; set; }
        public string NameBranch { get; set; }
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
        public string? Address { get; set; } //Full address
        public double DistanceKm { get; set; }
        public Guid SchoolId { get; set; }
    }
}
