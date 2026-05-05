namespace GradeX.Application.Features.Parent.Dto
{
    public class GetParentByIdDto
    {
        public string Id { get; set; }
        public Guid? ParentId { get; set; }
        public string FullName { get; set; }
        public string? NationalId { get; set; }  
        public Guid LKCountryId { get; set; }
        public string CountryName { get; set; }
        public Guid? NationalityId { get; set; }
        public string? NationalityName { get; set; }
        public IdentityType? IdentityType { get; set; } //نوع الهوية
        public string? PostalCode { get; set; } //الرمز البريدي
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
        public string? Token { get; set; }

        public bool PhoneNumberConfirmed { get; set; }
        public RelationshipType? RelationshipType { get; set; }
        public string? PictureProfilePath { get; set; }
        public string? EducationalCustodyPath { get; set; }
        public string? ElectronicSignature { get; set; } //الإمضاء الإلكتروني
        public List<ParentContractDto>? Contracts { get; set; } = new List<ParentContractDto>();
    }
    public class ParentContractDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public bool IsSigned { get; set; }
        public DateTime? SignedAt { get; set; }
        public string? ContractNumber { get; set; }
        public string? ContractPdfUrl { get; set; }
    }
}
