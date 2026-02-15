namespace GradeX.Application.Features.School.School.Dtos
{
    public class GetSchoolByIdMobileDto
    {
        public Guid SchoolBranchId { get; set; }
        public string NameBranch { get; set; }
        public string City { get; set; }
        public string? CodeSchoolCity { get; set; }
        public string Neighborhood { get; set; }
        public string Region { get; set; }
        public string Street { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNumber { get; set; }
        public string LandlineNumber { get; set; }
        public virtual ICollection<GetAllTeacherMobileDto> Teachers { get; set; } = new HashSet<GetAllTeacherMobileDto>();
        public virtual ICollection<GetAllFacilitiesMobileDto> Facilities { get; set; } = new HashSet<GetAllFacilitiesMobileDto>();
        public virtual ICollection<GetAllSchoolImageAttachmentMobileDto> SchoolImagesAttachments { get; set; } = new HashSet<GetAllSchoolImageAttachmentMobileDto>();
    }
    public class GetAllSchoolImageAttachmentMobileDto
    {
        public Guid Id { get; set; }
        public string AttachmentFile { get; set; }
    }
    public class GetAllFacilitiesMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }
    public class GetAllTeacherMobileDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string PictureProfilePath { get; set; }
        public virtual GetAllLkTeacherLevelMobileDto? LKTeacherLevel { get; set; }
        public virtual GetAllLKAdminstrativeMobileDto? LKAdministrativePosition { get; set; }
    }
    public class GetAllLkTeacherLevelMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class GetAllLKAdminstrativeMobileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
