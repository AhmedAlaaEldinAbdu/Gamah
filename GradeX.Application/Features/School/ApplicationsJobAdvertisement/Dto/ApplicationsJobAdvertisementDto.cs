

using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto
{
    public class ApplicationsJobAdvertisementDto
    {
        public Guid Id { get; set; }

        public Guid JobAdvertisementId { get; set; }

        public Guid? TeacherId { get; set; }
        public  string FullName { get; set; }
        public  string PhoneNumber { get; set; }
        public  string Email { get; set; }
        // العنوان
        public Guid LKCountryId { get; set; }
        public string lKCountryNameAr { get; set; }
        public string lKCountryNameEn { get; set; }
        public Guid? RegionId { get; set; }
        public string? RegionNameAr { get; set; }
        public string? RegionNameEn { get; set; }
        public Guid? CityId { get; set; }
        public string? CityNameAr { get; set; }
        public string? CityNameEn { get; set; }

        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
        //
        public Guid NationalityId { get; set; }
        public string NationalityNameAr { get; set; }
        public string NationalityNameEn { get; set; }
        public WorkShedule WorkShedule { get; set; }  // نوع الدوام

        public bool UseProfileResume { get; set; }
        public string? ResumeFile { get; set; }
        public string? ProfessionalLicenseFile { get; set; }



        public ApplicationStatus? ApplicationStatus { get; set; }

        public double ExperienceYears { get; set; }  // عدد سنين الخيره
        public List<QualificationDto>? lKQualificationDtos { get; set; }
    }

    public class QualificationDto
    {
        public Guid Id { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
    }
}
