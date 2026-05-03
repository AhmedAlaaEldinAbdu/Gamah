using GradeX.Application.Features.Parent.Dto;

namespace GradeX.Application.Features.Parent.Command.Update
{
    public class UpdateParentCommand : IRequest<ResponseResult<GetParentByIdDto>>
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public Guid LKCountryId { get; set; }
        public Guid NationalityId { get; set; }
        public IdentityType? IdentityType { get; set; } //نوع الهوية

        public string? PostalCode { get; set; } //الرمز البريدي
        public AppLanguage appLanguage { get; set; }
        public UserType UserType { get; set; }
        public Guid? RegionId { get; set; }
        public Guid? CityId { get; set; }
        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? LocationUrl { get; set; }
        public RelationshipType? RelationshipType { get; set; }
        public IFormFile? PictureProfile { get; set; }
        public IFormFile? EducationalCustody { get; set; }
        public IFormFile? ContractPdfUrl { get; set; }  //رابط ملف العقد بعد التوقيع
    }
}
