namespace GradeX.Application.Features.Teachers.Dto
{
    public class GetTeacherByIdDto
    {
        public Guid TeacherId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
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
        public string? Token { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public string? PictureProfilePath { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BerthDate { get; set; }
        public Guid NationalityId { get; set; }
        public string NationalityName { get; set; }
    }
}
