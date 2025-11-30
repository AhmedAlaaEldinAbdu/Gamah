using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.Dto
{
    public class GetPersonalDateByIdDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }

        public string? PictureProfilePath { get; set; }
        public PersonalDateDto personalData { get; set; }
        public List<QualificationDto> Qualifications { get;set; } = new List<QualificationDto>();
        public List<TrainingCourseDto> TrainingCourses { get; set; } = new List<TrainingCourseDto>();
        public List<LanguageDto> Languages { get; set; } = new List<LanguageDto>();
        public TechnicalSkillDto technicalSkill { get; set; }

        public AttachmentDto attachment { get; set; }


    }

    public class PersonalDateDto
    {
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public SocialStatus? SocialStatus { get; set; }
        public string NationalAr { get; set; }
        public string NationalEn { get; set; }

        public string CountryAr { get; set; }
        public string CountryEN { get; set; }

        public string? CountryOfResidenceAR { get; set; }
        public string? CountryOfResidenceEN { get; set; }

        public IdentityType? IdentityType { get; set; }
        public string? IdentityNumber { get; set; }
        public DateTime BerthDate { get; set; }
        public string? RegionAr { get; set; }
        public string? RegionEn { get; set; }
        public string? CityAR { get; set; }
        public string? CityEn { get; set; }
        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationUrl { get; set; }

    }
    public class QualificationDto
    {
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public DateTime? GraduationYear { get; set; }
        public string? College { get; set; }
        public string? Specialty { get; set; }
        public QualificationStudyType? QualificationStudyType { get; set; }
    }
    public class TrainingCourseDto
    {
        public string Name { get; set; }

        public string ProviderName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
    public class LanguageDto
    {
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string LevelArabicName { get; set; }
        public string LevelEnglishName { get; set; }
    }
    public class TechnicalSkillDto
    {
        public string LevelArabicName { get; set; }
        public string LevelEnglishName { get; set; }
        public List<TechnicalAppDto> technicalApps { get; set; } = new List<TechnicalAppDto>();
             
    }
    public class TechnicalAppDto
    {
        public string Name { get; set; }
    }
    public class AttachmentDto
    {
        public string? ResumeFile { get; set; }
        public List<string> TrainingCoursecertificateUrls { get; set; } = new List<string>();
        public List<string> QualificationcertificateUrls { get; set; } = new List<string>();


    }
}
