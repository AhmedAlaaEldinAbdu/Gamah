using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.School.School.Dtos
{
    public class SchoolDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid AcademicSystemId { get; set; }
        public DateTime FoundingDate { get; set; }
        public string About { get; set; }
        public string Services { get; set; }
        public string? NumberOfStudents { get; set; }
        public string? NumberOfTeachers { get; set; }
        public bool IsCurrentSystem { get; set; }
        public virtual ICollection<LicensesAttachmentDto> LicensesAttachments { get; set; } = new List<LicensesAttachmentDto>();
        public int ApplicationFeaturesId { get; set; }
        public virtual FinancialDataDto FinancialData { get; set; }
        public string email { get; set; }
        public string WebSite { get; set; }
        public string phoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public string CommunicationOfficer { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public SchoolStatus SchoolStatus { get; set; } = SchoolStatus.Pending;
        public bool OtherBranches { get; set; }
        public virtual ICollection<SchoolBranchesDto> SchoolBranches { get; set; } = new List<SchoolBranchesDto>();
        public virtual ICollection<FacilitiesDto> Facilities { get; set; } = new List<FacilitiesDto>();
    }
    public class LicensesAttachmentDto
    {
        public Guid Id { get; set; }
        public IFormFile AttachmentFile { get; set; }
        public string AttachmentName { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class FinancialDataDto
    {
        public Guid Id { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public string AccountNumber { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class FacilitiesDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public Guid SchoolId { get; set; }
    }
    public class SchoolBranchesDto
    {
        public Guid Id { get; set; }
        public int LKCountryId { get; set; }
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
