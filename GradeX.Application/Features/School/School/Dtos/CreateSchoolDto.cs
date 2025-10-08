using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.School.School.Dtos
{
    public class CreateSchoolDto
    {
        public string Name { get; set; }
        public Guid AcademicSystemId { get; set; }
        public DateTime FoundingDate { get; set; }
        public string About { get; set; }
        public string Services { get; set; }
        public string? NumberOfStudents { get; set; }
        public string? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual ICollection<CreateLicensesAttachmentDto> LicensesAttachments { get; set; } = new List<CreateLicensesAttachmentDto>();
        public Guid ApplicationFeaturesId { get; set; }
        public virtual CreateFinancialDataDto FinancialData { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public SchoolStatus SchoolStatus { get; set; } = SchoolStatus.Pending;
        public bool OtherBranches { get; set; }
        public virtual ICollection<CreateSchoolBranchesDto> SchoolBranches { get; set; } = new List<CreateSchoolBranchesDto>();
        public virtual ICollection<CreateFacilitiesDto> Facilities { get; set; } = new List<CreateFacilitiesDto>();
    }
    public class CreateLicensesAttachmentDto
    {
        public IFormFile AttachmentFile { get; set; }
        public string AttachmentName { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class CreateFinancialDataDto
    {
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string AccountNumber { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class CreateFacilitiesDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class CreateSchoolBranchesDto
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
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public Guid SchoolId { get; set; }
    }
}
