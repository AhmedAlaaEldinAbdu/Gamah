using GradeX.Application.Features.Teachers.Dto;
using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Features.Teachers.Command.Edit
{
    public class EditTeacherCommand : IRequest<TeacherResponseResult<GetTeacherByIdDto>>
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public Guid LKCountryId { get; set; }
        public AppLanguage appLanguage { get; set; }
        public UserType UserType { get; set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? CityId { get; set; }
        public Guid? RegionId { get; set; }
        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationUrl { get; set; }
        public IFormFile? PictureProfilePath { get; set; }
        public QualificationType Job { get; set; }
        public DateTime BirthDate { get; set; }
        public Guid NationalityId { get; set; }
        public string? Indrodaction { get; set; }
        public SocialStatus? SocialStatus { get; set; }
        public IdentityType? IdentityType { get; set; }
        public string? IdentityNumber { get; set; }
        public virtual List<EditTeacherLkQualificationDto>? Qualifications { get; set; } = new List<EditTeacherLkQualificationDto>();
        public virtual List<EditTeacherExperienceDto>? Experience { get; set; } = new List<EditTeacherExperienceDto>();
        public virtual List<EditTeacherLanguageDto>? Languages { get; set; } = new List<EditTeacherLanguageDto>();
        public virtual List<EditTeacherCourseDto>? Courses { get; set; } = new List<EditTeacherCourseDto>();
        public virtual List<EditTeacherMaterialDto>? Materials { get; set; } = new List<EditTeacherMaterialDto>();
        public IFormFile? ResumeFile { get; set; }
        public IFormFile? IntroVideo { get; set; }
    }
    public class EditTeacherLkQualificationDto
    {
        public Guid? Id { get; set; }
        public Guid LKQualificationId { get; set; }
        public int GraduationYear { get; set; }
        public Guid? CountryUniversityId { get; set; }
        public Guid? LKUniversityId { get; set; }
        public string College { get; set; }
        public string? Specialty { get; set; }
        public IFormFile? certificateUrl { get; set; }
        public QualificationStudyType? QualificationStudyType { get; set; }
    }
    public class EditTeacherExperienceDto
    {
        public Guid? Id { get; set; }
        public Guid? LKTeacherLevelId { get; set; }
        public string? SchoolName { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsPresent { get; set; }
        public virtual List<EditTeacherExperienceStageDto>? Stages { get; set; } = new List<EditTeacherExperienceStageDto>();
        public virtual List<EditTeacherExperienceAttachmentDto>? Attachments { get; set; } = new List<EditTeacherExperienceAttachmentDto>();
    }
    public class EditTeacherMaterialDto
    {
        public Guid MaterialId {  get; set; }
    }
    public class EditTeacherExperienceStageDto
    {
        public Guid LKSchoolStageId { get; set; }
    }
    public class EditTeacherExperienceAttachmentDto
    {
        public Guid? Id { get; set; }
        public IFormFile? File { get; set; }
        public string Name { get; set; }
    }
    public class EditTeacherLanguageDto
    {
        public Guid LKLanguageId { get; set; }
        public Guid LKLanguageLevelId { get; set; }
    }
    public class EditTeacherCourseDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string ProviderName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public IFormFile? CertificateImage { get; set; }
    }
}
